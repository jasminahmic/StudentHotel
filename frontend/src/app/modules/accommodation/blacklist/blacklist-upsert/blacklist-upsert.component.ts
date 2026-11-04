import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { MatDialog } from '@angular/material/dialog';
import { AbstractControl, FormBuilder, ValidationErrors, Validators } from '@angular/forms';
import { Observable, catchError, debounceTime, distinctUntilChanged, filter, of, startWith, switchMap } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import {
  BLACKLIST_CATEGORIES,
  BLACKLIST_CATEGORY_KEYS,
  BLACKLIST_CONSTRAINTS,
  BLACKLIST_ERROR_KEYS,
  BlacklistCandidateDto,
  GetBlacklistEntryByIdQueryDto
} from '../../../../api-services/blacklist/blacklist-api.models';
import { BlacklistApiService } from '../../../../api-services/blacklist/blacklist-api.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import {
  ContractStatus,
  ListContractsQueryDto,
  ListContractsRequest
} from '../../../../api-services/contracts/contracts-api.models';
import { ContractsApiService } from '../../../../api-services/contracts/contracts-api.service';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { DialogButton, DialogType } from '../../../shared/models/dialog-config.model';
import { NetworkStatusService } from '../../../../core/services/offline/network-status.service';
import {
  MoveOutDialogComponent,
  MoveOutDialogData
} from '../../contracts/move-out-dialog/move-out-dialog.component';

/** The student field holds the text while typing, and the student object once one is picked. */
function studentSelectedValidator(control: AbstractControl): ValidationErrors | null {
  const v = control.value;
  if (!v) return null; // "required" handles an empty field
  return typeof v === 'object' ? null : { studentNotSelected: true };
}

/** Length checked on the trimmed text, the same way the backend saves it. */
function trimmedLengthValidator(min: number, max: number) {
  return (control: AbstractControl): ValidationErrors | null => {
    const length = (control.value ?? '').trim().length;
    if (length === 0) return null; // "required" handles an empty field
    if (length < min) return { minlength: { requiredLength: min } };
    if (length > max) return { maxlength: { requiredLength: max } };
    return null;
  };
}

/**
 * Add and edit blacklist entry, in the admin and reception area.
 * .../blacklist/add        -> add mode (pick a student)
 * .../blacklist/:id/edit   -> edit mode (category and reason; the student stays)
 */
@Component({
  selector: 'app-blacklist-upsert',
  standalone: false,
  templateUrl: './blacklist-upsert.component.html',
  styleUrl: './blacklist-upsert.component.scss'
})
export class BlacklistUpsertComponent
  extends BaseFormComponent<GetBlacklistEntryByIdQueryDto>
  implements OnInit {

  private api = inject(BlacklistApiService);
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);
  private contractsApi = inject(ContractsApiService);
  private dialogHelper = inject(DialogHelperService);
  private dialog = inject(MatDialog);
  /** Story #18 (PWA): this page needs the server, so saving is off while offline. */
  network = inject(NetworkStatusService);

  entryId: number | null = null;
  students$: Observable<BlacklistCandidateDto[]> = of([]);

  categories = BLACKLIST_CATEGORIES;
  categoryKeys = BLACKLIST_CATEGORY_KEYS;
  reasonMaxLength = BLACKLIST_CONSTRAINTS.reasonMaxLength;

  ngOnInit(): void {
    const id = this.route.snapshot.params['id'];
    this.entryId = id ? +id : null;

    this.form = this.fb.group({
      student: [null, [Validators.required, studentSelectedValidator]],
      category: [null, [Validators.required]],
      reason: ['', [
        Validators.required,
        trimmedLengthValidator(BLACKLIST_CONSTRAINTS.reasonMinLength, BLACKLIST_CONSTRAINTS.reasonMaxLength)
      ]]
    });

    this.initForm(this.entryId !== null);

    if (this.isEditMode) {
      // The student cannot be changed, so the field is not part of the form
      this.form.removeControl('student');
    } else {
      // Student search: 300 ms after typing stops; a picked student (object) does not search again
      this.students$ = this.form.get('student')!.valueChanges.pipe(
        startWith(''),
        filter(v => typeof v === 'string' || v === null),
        debounceTime(300),
        distinctUntilChanged(),
        switchMap(search => this.api.candidates(search).pipe(catchError(() => of([])))),
        takeUntilDestroyed(this.destroyRef)
      );
    }
  }

  protected loadData(): void {
    this.startLoading();

    this.api.getById(this.entryId!).subscribe({
      next: (entry) => {
        // A lifted entry is history and cannot be edited (the backend refuses it too)
        if (!entry.isActive) {
          this.stopLoading();
          this.toaster.error(this.translate.instant('BLACKLIST.ERRORS.ALREADY_LIFTED'));
          this.goBack();
          return;
        }
        this.model = entry;
        this.form.patchValue({ category: entry.category, reason: entry.reason });
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading();
        this.toaster.error(this.translate.instant('BLACKLIST.ERROR_NOT_FOUND'));
        console.error('Load blacklist entry error:', err);
        this.goBack();
      }
    });
  }

  displayStudent = (s: BlacklistCandidateDto | string | null): string =>
    !s ? '' : typeof s === 'string' ? s : `${s.firstname} ${s.lastname}`.trim() || s.email;

  /** Translation key + params of the first error of a touched control, or null. */
  getError(controlName: string): { key: string; params?: any } | null {
    const control = this.form.get(controlName);
    if (!control?.errors || !control.touched) {
      return null;
    }

    const e = control.errors;
    if (e['required']) return { key: 'VALIDATION.REQUIRED' };
    if (e['studentNotSelected']) return { key: 'BLACKLIST.FORM.STUDENT_NOT_SELECTED' };
    if (e['minlength']) return { key: 'VALIDATION.MIN_LENGTH', params: { min: e['minlength'].requiredLength } };
    if (e['maxlength']) return { key: 'VALIDATION.MAX_LENGTH', params: { max: e['maxlength'].requiredLength } };
    return { key: 'VALIDATION.CUSTOM' };
  }

  protected save(): void {
    if (this.form.invalid || this.isLoading) {
      return;
    }

    this.startLoading();

    const v = this.form.value;
    const reason: string = v.reason.trim();

    const request$: Observable<unknown> = this.isEditMode
      ? this.api.update(this.entryId!, { category: v.category, reason })
      : this.api.create({ studentId: v.student.id, category: v.category, reason });

    request$.subscribe({
      next: () => {
        this.toaster.success(this.translate.instant(
          this.isEditMode ? 'BLACKLIST.DIALOGS.SUCCESS_UPDATE' : 'BLACKLIST.DIALOGS.SUCCESS_CREATE'
        ));
        if (this.isEditMode) {
          this.stopLoading();
          this.goBack();
        } else {
          this.offerMoveOut(v.student);
        }
      },
      error: (err: HttpErrorResponse) => this.handleSaveError(err)
    });
  }

  // === Move out after adding (optional) ===

  /**
   * The blacklist does not end a stay by itself. If the new student lives here now,
   * ask whether to move them out; "Move out" opens the normal move-out dialog (date + note),
   * so the contract ends with a real date and the bed count stays correct.
   */
  private offerMoveOut(student: BlacklistCandidateDto): void {
    const request = new ListContractsRequest();
    request.search = student.email;
    request.status = ContractStatus.Active;
    request.paging.pageSize = 5;

    this.contractsApi.list(request).subscribe({
      next: (page) => {
        this.stopLoading();
        const contract = page.items.find(c => c.studentId === student.id);
        if (!contract) {
          this.goBack(); // does not live here, nothing to ask
          return;
        }
        this.askMoveOut(contract);
      },
      error: (err) => {
        // The entry is saved; only the optional question is skipped
        this.stopLoading();
        console.error('Load current contract error:', err);
        this.goBack();
      }
    });
  }

  private askMoveOut(contract: ListContractsQueryDto): void {
    this.dialogHelper.showCustom({
      type: DialogType.QUESTION,
      titleKey: 'BLACKLIST.MOVE_OUT_PROMPT.TITLE',
      messageKey: 'BLACKLIST.MOVE_OUT_PROMPT.MESSAGE',
      messageParams: { name: contract.studentName, room: contract.roomNumber },
      icon: 'meeting_room',
      disableClose: true,
      buttons: [
        { type: DialogButton.NO, translationKey: 'BLACKLIST.MOVE_OUT_PROMPT.NOT_NOW' },
        { type: DialogButton.YES, translationKey: 'BLACKLIST.MOVE_OUT_PROMPT.MOVE_OUT', color: 'warn' }
      ]
    }).subscribe(result => {
      if (result?.button !== DialogButton.YES) {
        this.goBack();
        return;
      }

      const data: MoveOutDialogData = {
        contractId: contract.id,
        studentName: contract.studentName,
        studentEmail: contract.studentEmail,
        roomNumber: contract.roomNumber,
        startDate: contract.startDate
      };

      // Whether they confirm or cancel the move-out, the entry is saved: back to the list
      this.dialog
        .open(MoveOutDialogComponent, { data, width: '480px', maxWidth: '95vw' })
        .afterClosed()
        .subscribe(() => this.goBack());
    });
  }

  /** 409 = a rule on the backend failed; show why instead of a general error. */
  private handleSaveError(err: HttpErrorResponse): void {
    const code: string | undefined = err.error?.code;
    const ruleKey = code ? BLACKLIST_ERROR_KEYS[code] : undefined;

    if (err.status === 409 && ruleKey) {
      if (code === 'blacklist.already_listed' || code === 'blacklist.not_student') {
        this.form.get('student')?.reset(); // pick another student
      }
      this.stopLoading(this.translate.instant(ruleKey));
      return;
    }

    this.stopLoading(this.translate.instant(
      this.isEditMode ? 'BLACKLIST.DIALOGS.ERROR_UPDATE' : 'BLACKLIST.DIALOGS.ERROR_CREATE'
    ));
    console.error('Save blacklist entry error:', err);
  }

  onCancel(): void {
    this.goBack();
  }

  /** Back to the list of the current area (.../blacklist/add -> .., .../blacklist/5/edit -> ../..). */
  private goBack(): void {
    this.router.navigate([this.isEditMode ? '../..' : '..'], { relativeTo: this.route });
  }
}
