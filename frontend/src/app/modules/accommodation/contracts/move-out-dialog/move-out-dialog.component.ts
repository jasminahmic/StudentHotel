import { Component, inject, OnInit } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { BaseComponent } from '../../../../core/components/base-classes/base-component';
import { ContractsApiService } from '../../../../api-services/contracts/contracts-api.service';
import { MOVE_OUT_ERROR_KEYS, MoveOutCommand } from '../../../../api-services/contracts/contracts-api.models';
import { ToasterService } from '../../../../core/services/toaster.service';
import { NetworkStatusService } from '../../../../core/services/offline/network-status.service';
import { OfflineQueueService } from '../../../../core/services/offline/offline-queue.service';
import { CONTRACT_CONSTRAINTS, MoveInFormService } from '../services/move-in-form.service';

/** What the page that opens the dialog passes in. */
export interface MoveOutDialogData {
  contractId: number;
  studentName: string;
  studentEmail: string;
  roomNumber: string;
  /** Move-in date, 'yyyy-MM-dd' */
  startDate: string;
}

/**
 * Move-out dialog: date + optional note, then ends the contract.
 * Opened from the contracts list and from the room details page.
 * Closes with true when the contract was ended (the page then reloads its data).
 * Offline (story #18, PWA, reception only): the move-out is saved in the offline queue with the
 * date that was picked, and sent when the connection is back.
 */
@Component({
  selector: 'app-move-out-dialog',
  standalone: false,
  templateUrl: './move-out-dialog.component.html',
  styleUrl: './move-out-dialog.component.scss',
  // Reused for its date helpers and error messages (same date rules as move-in)
  providers: [MoveInFormService]
})
export class MoveOutDialogComponent extends BaseComponent implements OnInit {
  data = inject<MoveOutDialogData>(MAT_DIALOG_DATA);
  private dialogRef = inject(MatDialogRef<MoveOutDialogComponent, boolean>);
  private fb = inject(FormBuilder);
  private api = inject(ContractsApiService);
  private formService = inject(MoveInFormService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private network = inject(NetworkStatusService);
  private offlineQueue = inject(OfflineQueueService);

  form!: FormGroup;
  noteMaxLength = CONTRACT_CONSTRAINTS.noteMaxLength;

  // Same limits as MoveOutCommandValidator: not in the future, at most 30 days back,
  // and not before the move-in date
  maxEndDate = MoveInFormService.today();
  minEndDate!: Date;

  /** true once the contract is ended (also when someone else ended it in the meantime). */
  private changed = false;

  ngOnInit(): void {
    const startDate = MoveInFormService.fromDateOnly(this.data.startDate);
    const earliest = MoveInFormService.addDays(this.maxEndDate, -CONTRACT_CONSTRAINTS.endDateMaxDaysInPast);
    this.minEndDate = startDate > earliest ? startDate : earliest;

    this.form = this.fb.group({
      endDate: [this.maxEndDate, [Validators.required]],
      note: ['', [Validators.maxLength(CONTRACT_CONSTRAINTS.noteMaxLength)]]
    });
  }

  getError(controlName: string) {
    return this.formService.getError(this.form, controlName);
  }

  onConfirm(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.isLoading) {
      return;
    }

    this.startLoading();

    const v = this.form.value;
    const command: MoveOutCommand = {
      endDate: MoveInFormService.toDateOnly(v.endDate),
      note: v.note?.trim() || null
    };

    // No connection: do not even try, save it for later
    if (!this.network.online() && this.offlineQueue.canQueue()) {
      this.saveOffline(command);
      return;
    }

    this.api.moveOut(this.data.contractId, command).subscribe({
      next: () => {
        this.stopLoading();
        this.toaster.success(this.translate.instant('CONTRACTS.MOVE_OUT_FORM.SUCCESS', { room: this.data.roomNumber }));
        this.dialogRef.close(true);
      },
      error: (err: HttpErrorResponse) => {
        // Status 0 = the server did not answer (connection lost on the way): save it for later too
        if (err.status === 0 && this.offlineQueue.canQueue()) {
          this.saveOffline(command);
          return;
        }
        this.handleError(err);
      }
    });
  }

  /** Puts the move-out in the offline queue; it is sent when the connection is back. */
  private saveOffline(command: MoveOutCommand): void {
    this.offlineQueue
      .add('move-out', this.data.contractId, command, this.data.studentName)
      .then(() => {
        this.stopLoading();
        this.toaster.info(this.translate.instant('PWA.QUEUED_MOVE_OUT', { student: this.data.studentName }), 5000);
        this.dialogRef.close(true);
      })
      .catch((e) => {
        console.error('Could not save the move-out offline', e);
        this.stopLoading(this.translate.instant('PWA.QUEUE_ERROR'));
      });
  }

  /** 409 = a rule on the backend failed; show why instead of a general error. */
  private handleError(err: HttpErrorResponse): void {
    const code: string | undefined = err.error?.code;
    const ruleKey = code ? MOVE_OUT_ERROR_KEYS[code] : undefined;

    if (err.status === 409 && ruleKey) {
      if (code === 'contracts.already_ended') {
        this.changed = true; // the list behind the dialog is out of date
        this.form.disable();
      }
      this.stopLoading(this.translate.instant(ruleKey));
      return;
    }

    this.stopLoading(this.translate.instant('CONTRACTS.MOVE_OUT_FORM.ERROR_SAVE'));
    console.error('Move-out error:', err);
  }

  onCancel(): void {
    this.dialogRef.close(this.changed);
  }
}
