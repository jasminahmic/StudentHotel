import { Component, inject, OnInit } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, FormGroup, FormGroupDirective, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import {
  ABSENCE_CONSTRAINTS,
  ABSENCE_ERROR_KEYS,
  ABSENCE_STATUS_KEYS,
  AbsenceStatus,
  ListMyAbsenceNoticesQueryDto,
  ListMyAbsenceNoticesRequest
} from '../../../api-services/absence-notices/absence-notices-api.models';
import { AbsenceNoticesApiService } from '../../../api-services/absence-notices/absence-notices-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { ToasterService } from '../../../core/services/toaster.service';
import { MoveInFormService } from '../../accommodation/contracts/services/move-in-form.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';

/**
 * "My absences" (/student/absences): the student reports when they leave and return,
 * sees their notices, and ends one with "I'm back" (while away) or "Cancel" (before leaving).
 * Date limits are set on the datepickers ([min]/[max]), same as the move-in form.
 */
@Component({
  selector: 'app-my-absences',
  standalone: false,
  templateUrl: './my-absences.component.html',
  styleUrl: './my-absences.component.scss'
})
export class MyAbsencesComponent
  extends BaseListPagedComponent<ListMyAbsenceNoticesQueryDto, ListMyAbsenceNoticesRequest>
  implements OnInit {

  private api = inject(AbsenceNoticesApiService);
  private fb = inject(FormBuilder);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  form!: FormGroup;
  isSaving = false;

  noteMaxLength = ABSENCE_CONSTRAINTS.noteMaxLength;
  today = MoveInFormService.today();
  leaveMax = MoveInFormService.addDays(this.today, ABSENCE_CONSTRAINTS.leaveDateMaxDaysInFuture);

  displayedColumns: string[] = [
    'leaveDate',
    'returnDate',
    'roomNumber',
    'status',
    'note',
    'actions'
  ];

  AbsenceStatus = AbsenceStatus;

  constructor() {
    super();
    this.request = new ListMyAbsenceNoticesRequest();
    this.request.paging.pageSize = 10;
    // Newest absence first
    this.request.sortBy = 'leaveDate';
    this.request.sortDescending = true;
  }

  ngOnInit(): void {
    this.form = this.fb.group({
      leaveDate: [this.today, [Validators.required]],
      returnDate: [null, [Validators.required]],
      note: ['', [Validators.maxLength(ABSENCE_CONSTRAINTS.noteMaxLength)]]
    });

    this.initList();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.my(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('ABSENCES.ERROR_LOAD'));
        console.error('Load my absences error:', err);
      }
    });
  }

  /** The return date is at least one day after leaving and within the longest allowed absence. */
  get returnMin(): Date {
    return MoveInFormService.addDays(this.form.value.leaveDate ?? this.today, 1);
  }

  get returnMax(): Date {
    return MoveInFormService.addDays(this.form.value.leaveDate ?? this.today, ABSENCE_CONSTRAINTS.maxDurationDays);
  }

  statusKey(a: ListMyAbsenceNoticesQueryDto): string {
    return ABSENCE_STATUS_KEYS[a.status];
  }

  /** CSS class of the status chip. */
  statusClass(a: ListMyAbsenceNoticesQueryDto): string {
    return AbsenceStatus[a.status].toLowerCase();
  }

  /** Translation key of a date field's error, or null when the field is fine. */
  dateErrorKey(field: 'leaveDate' | 'returnDate'): string | null {
    const errors = this.form.get(field)?.errors;
    if (!errors) return null;
    if (errors['matDatepickerParse']) return 'VALIDATION.DATE';
    if (errors['required']) return 'VALIDATION.REQUIRED';
    return field === 'leaveDate' ? 'ABSENCES.FORM.LEAVE_RANGE' : 'ABSENCES.FORM.RETURN_RANGE';
  }

  // === Report an absence ===

  onSubmit(formDirective: FormGroupDirective): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.isSaving) {
      return;
    }

    this.isSaving = true;
    const v = this.form.value;

    this.api.create({
      leaveDate: MoveInFormService.toDateOnly(v.leaveDate),
      returnDate: MoveInFormService.toDateOnly(v.returnDate),
      note: v.note?.trim() || null
    }).subscribe({
      next: () => {
        this.isSaving = false;
        this.toaster.success(this.translate.instant('ABSENCES.FORM.SUCCESS'));
        // Through the directive, so the empty required fields do not turn red
        formDirective.resetForm({ leaveDate: this.today, returnDate: null, note: '' });
        this.loadPagedData();
      },
      error: (err: HttpErrorResponse) => {
        this.isSaving = false;
        this.showError(err, 'ABSENCES.FORM.ERROR_SAVE');
      }
    });
  }

  // === I'm back / Cancel ===

  /** Away -> "I'm back"; upcoming -> "Cancel". Finished notices have no button. */
  onEnd(a: ListMyAbsenceNoticesQueryDto): void {
    const isAway = a.status === AbsenceStatus.Away;

    this.dialogHelper
      .confirm(
        isAway ? 'ABSENCES.DIALOGS.BACK_TITLE' : 'ABSENCES.DIALOGS.CANCEL_TITLE',
        isAway ? 'ABSENCES.DIALOGS.BACK_MESSAGE' : 'ABSENCES.DIALOGS.CANCEL_MESSAGE',
        undefined,
        isAway ? 'home' : 'event_busy'
      )
      .subscribe(result => {
        if (result && result.button === DialogButton.YES) {
          this.endNotice(a, isAway);
        }
      });
  }

  private endNotice(a: ListMyAbsenceNoticesQueryDto, isAway: boolean): void {
    this.api.end(a.id).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant(isAway ? 'ABSENCES.DIALOGS.BACK_SUCCESS' : 'ABSENCES.DIALOGS.CANCEL_SUCCESS'));
        this.loadPagedData();
      },
      error: (err: HttpErrorResponse) => {
        this.showError(err, 'ABSENCES.DIALOGS.ERROR');
        this.loadPagedData();
      }
    });
  }

  /** 409 with a known code -> its message; anything else -> the fallback message. */
  private showError(err: HttpErrorResponse, fallbackKey: string): void {
    const code: string | undefined = err.error?.code;
    const key = (err.status === 409 && code && ABSENCE_ERROR_KEYS[code]) || fallbackKey;
    this.toaster.error(this.translate.instant(key));
    console.error('Absence notice error:', err);
  }
}
