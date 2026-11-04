import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { formatDate } from '@angular/common';
import { Observable, catchError, debounceTime, distinctUntilChanged, filter, of, startWith, switchMap } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import {
  FreeRoomDto,
  MoveInCommand,
  StudentWithoutRoomDto
} from '../../../../api-services/contracts/contracts-api.models';
import { ContractsApiService } from '../../../../api-services/contracts/contracts-api.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { CONTRACT_CONSTRAINTS, MoveInFormService } from '../services/move-in-form.service';
import { NetworkStatusService } from '../../../../core/services/offline/network-status.service';

/** Backend business-rule codes -> translation key of the message shown above the form. */
const RULE_ERROR_KEYS: Record<string, string> = {
  'contracts.room_full': 'CONTRACTS.ERRORS.ROOM_FULL',
  'contracts.room_inactive': 'CONTRACTS.ERRORS.ROOM_INACTIVE',
  'contracts.student_has_contract': 'CONTRACTS.ERRORS.STUDENT_HAS_CONTRACT',
  'contracts.not_student': 'CONTRACTS.ERRORS.NOT_STUDENT',
  'contracts.student_disabled': 'CONTRACTS.ERRORS.STUDENT_DISABLED',
  'contracts.student_blacklisted': 'CONTRACTS.ERRORS.STUDENT_BLACKLISTED',
};

/**
 * Move-in page: pick a student without a room, a room with a free bed and the dates.
 * Used in the admin and the reception area (.../contracts/move-in).
 */
@Component({
  selector: 'app-move-in',
  standalone: false,
  templateUrl: './move-in.component.html',
  styleUrl: './move-in.component.scss',
  providers: [MoveInFormService]
})
export class MoveInComponent
  extends BaseFormComponent<void>
  implements OnInit {

  private api = inject(ContractsApiService);
  private formService = inject(MoveInFormService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private dialogHelper = inject(DialogHelperService);
  private destroyRef = inject(DestroyRef);
  /** Story #18 (PWA): this page needs the server, so saving is off while offline. */
  network = inject(NetworkStatusService);

  students$!: Observable<StudentWithoutRoomDto[]>;
  rooms: FreeRoomDto[] = [];
  roomsLoaded = false;

  noteMaxLength = CONTRACT_CONSTRAINTS.noteMaxLength;

  // Same limits as MoveInCommandValidator on the backend
  minStartDate = MoveInFormService.addDays(MoveInFormService.today(), -CONTRACT_CONSTRAINTS.startDateMaxDaysInPast);
  maxStartDate = MoveInFormService.addDays(MoveInFormService.today(), CONTRACT_CONSTRAINTS.startDateMaxDaysInFuture);

  ngOnInit(): void {
    this.initForm(false);
    this.form = this.formService.createForm();

    // Student search: 300 ms after typing stops; a picked student (object) does not search again
    this.students$ = this.form.get('student')!.valueChanges.pipe(
      startWith(''),
      filter(v => typeof v === 'string' || v === null),
      debounceTime(300),
      distinctUntilChanged(),
      switchMap(search => this.api.studentsWithoutRoom(search).pipe(catchError(() => of([])))),
      takeUntilDestroyed(this.destroyRef)
    );

    this.loadRooms();
  }

  // Add-only page, nothing to load in edit mode
  protected loadData(): void {}

  private loadRooms(): void {
    this.api.freeRooms().subscribe({
      next: (rooms) => {
        this.rooms = rooms;
        this.roomsLoaded = true;
        this.preselectRoom();
      },
      error: (err) => {
        this.errorMessage = this.translate.instant('CONTRACTS.MOVE_IN_FORM.ERROR_ROOMS');
        console.error('Load free rooms error:', err);
      }
    });
  }

  /**
   * Opened from the room details page (?roomId=5): pick that room, if it still has a free bed.
   * Only on the first load, so a room cleared after a failed save is not picked again.
   */
  private preselectRoom(): void {
    const roomId = Number(this.route.snapshot.queryParamMap.get('roomId'));
    const roomControl = this.form.get('roomId')!;

    if (roomId && !roomControl.dirty && roomControl.value == null && this.rooms.some(r => r.id === roomId)) {
      roomControl.setValue(roomId);
      roomControl.markAsDirty();
    }
  }

  // === Template helpers ===

  displayStudent = (s: StudentWithoutRoomDto | string | null): string =>
    !s ? '' : typeof s === 'string' ? s : `${s.firstname} ${s.lastname}`.trim() || s.email;

  /** End date: after the move-in date, at most 12 months later. */
  get minEndDate(): Date | null {
    const start: Date | null = this.form.get('startDate')?.value;
    return start ? MoveInFormService.addDays(start, 1) : null;
  }

  get maxEndDate(): Date | null {
    const start: Date | null = this.form.get('startDate')?.value;
    return start ? MoveInFormService.addMonths(start, CONTRACT_CONSTRAINTS.maxDurationMonths) : null;
  }

  get selectedRoom(): FreeRoomDto | undefined {
    return this.rooms.find(r => r.id === this.form.get('roomId')?.value);
  }

  getError(controlName: string) {
    return this.formService.getError(this.form, controlName);
  }

  // === Save ===

  protected save(): void {
    if (this.form.invalid || this.isLoading) {
      return;
    }

    const v = this.form.value;
    const student: StudentWithoutRoomDto = v.student;
    const room = this.selectedRoom!;

    // Moving in is a real step (it takes a bed and later creates charges), so ask first
    this.dialogHelper.confirm('CONTRACTS.MOVE_IN_FORM.CONFIRM_TITLE', 'CONTRACTS.MOVE_IN_FORM.CONFIRM_MESSAGE', {
      student: this.displayStudent(student),
      room: room.roomNumber,
      date: formatDate(v.startDate, 'dd.MM.yyyy', 'en-US')
    }, 'login').subscribe(result => {
      if (result?.button === DialogButton.YES) {
        this.performMoveIn();
      }
    });
  }

  private performMoveIn(): void {
    this.startLoading();

    const v = this.form.value;
    const command: MoveInCommand = {
      studentId: v.student.id,
      roomId: v.roomId,
      startDate: MoveInFormService.toDateOnly(v.startDate),
      plannedEndDate: MoveInFormService.toDateOnly(v.plannedEndDate),
      note: v.note?.trim() || null
    };

    this.api.moveIn(command).subscribe({
      next: () => {
        this.stopLoading();
        this.toaster.success(this.translate.instant('CONTRACTS.MOVE_IN_FORM.SUCCESS', { room: this.selectedRoom?.roomNumber }));
        this.goBack();
      },
      error: (err: HttpErrorResponse) => this.handleSaveError(err)
    });
  }

  /**
   * 409 = a rule on the backend failed, e.g. someone else took the last bed in the meantime.
   * The wrong field is cleared and its list reloaded, so the user can pick again.
   */
  private handleSaveError(err: HttpErrorResponse): void {
    const code: string | undefined = err.error?.code;
    const ruleKey = code ? RULE_ERROR_KEYS[code] : undefined;
    const roomNumber = this.selectedRoom?.roomNumber; // read before the room field is cleared

    if (err.status === 409 && ruleKey) {
      if (code!.startsWith('contracts.room_')) {
        this.form.get('roomId')?.reset();
        this.loadRooms();
      } else {
        this.form.get('student')?.reset();
      }
      this.stopLoading(this.translate.instant(ruleKey, { room: roomNumber }));
      return;
    }

    this.stopLoading(this.translate.instant('CONTRACTS.MOVE_IN_FORM.ERROR_SAVE'));
    console.error('Move-in error:', err);
  }

  onCancel(): void {
    this.goBack();
  }

  /** Back to the contracts list of the current area (/admin/contracts or /reception/contracts). */
  private goBack(): void {
    this.router.navigate(['..'], { relativeTo: this.route });
  }
}
