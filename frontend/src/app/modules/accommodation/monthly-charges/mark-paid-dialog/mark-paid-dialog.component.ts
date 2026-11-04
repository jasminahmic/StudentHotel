import { Component, inject, OnInit } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { BaseComponent } from '../../../../core/components/base-classes/base-component';
import { ListMonthlyChargesQueryDto } from '../../../../api-services/monthly-charges/monthly-charges-api.models';
import {
  MarkChargeAsPaidCommand,
  PAYMENT_ERROR_KEYS,
  PAYMENT_NOTE_MAX_LENGTH
} from '../../../../api-services/payments/payments-api.models';
import { PaymentsApiService } from '../../../../api-services/payments/payments-api.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { NetworkStatusService } from '../../../../core/services/offline/network-status.service';
import { OfflineQueueService } from '../../../../core/services/offline/offline-queue.service';

/**
 * Reception only: confirm an exceptional cash payment for an unpaid charge, with an optional
 * note (e.g. the receipt number). Students normally pay online with Stripe.
 * Closes with true when the charge was marked as paid (the list then reloads).
 * Offline (story #18, PWA): the payment is saved in the offline queue and sent when the
 * connection is back; the row then shows "Waiting to sync".
 */
@Component({
  selector: 'app-mark-paid-dialog',
  standalone: false,
  templateUrl: './mark-paid-dialog.component.html',
  styleUrl: './mark-paid-dialog.component.scss'
})
export class MarkPaidDialogComponent extends BaseComponent implements OnInit {
  charge = inject<ListMonthlyChargesQueryDto>(MAT_DIALOG_DATA);
  private dialogRef = inject(MatDialogRef<MarkPaidDialogComponent, boolean>);
  private fb = inject(FormBuilder);
  private api = inject(PaymentsApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private network = inject(NetworkStatusService);
  private offlineQueue = inject(OfflineQueueService);

  form!: FormGroup;
  noteMaxLength = PAYMENT_NOTE_MAX_LENGTH;

  /** true once the charge is paid (also when it was paid in the meantime, e.g. online). */
  private changed = false;

  ngOnInit(): void {
    this.form = this.fb.group({
      note: ['', [Validators.maxLength(PAYMENT_NOTE_MAX_LENGTH)]]
    });
  }

  onConfirm(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.isLoading) {
      return;
    }

    this.startLoading();

    const command: MarkChargeAsPaidCommand = { note: this.form.value.note?.trim() || null };

    // No connection: do not even try, save it for later
    if (!this.network.online() && this.offlineQueue.canQueue()) {
      this.saveOffline(command);
      return;
    }

    this.api.markAsPaid(this.charge.id, command).subscribe({
      next: () => {
        this.stopLoading();
        this.toaster.success(this.translate.instant('PAYMENTS.MARK_PAID.SUCCESS', { student: this.charge.studentName }));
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

  /** Puts the payment in the offline queue; it is sent when the connection is back. */
  private saveOffline(command: MarkChargeAsPaidCommand): void {
    this.offlineQueue
      .add('mark-paid', this.charge.id, command, this.charge.studentName)
      .then(() => {
        this.stopLoading();
        this.toaster.info(this.translate.instant('PWA.QUEUED_MARK_PAID', { student: this.charge.studentName }), 5000);
        this.dialogRef.close(true);
      })
      .catch((e) => {
        console.error('Could not save the payment offline', e);
        this.stopLoading(this.translate.instant('PWA.QUEUE_ERROR'));
      });
  }

  /** 409 = a rule on the backend failed; show why instead of a general error. */
  private handleError(err: HttpErrorResponse): void {
    const code: string | undefined = err.error?.code;
    const ruleKey = code ? PAYMENT_ERROR_KEYS[code] : undefined;

    if (err.status === 409 && ruleKey) {
      if (code === 'payments.already_paid') {
        this.changed = true; // the list behind the dialog is out of date
        this.form.disable();
      }
      this.stopLoading(this.translate.instant(ruleKey));
      return;
    }

    this.stopLoading(this.translate.instant('PAYMENTS.MARK_PAID.ERROR_SAVE'));
    console.error('Mark as paid error:', err);
  }

  onCancel(): void {
    this.dialogRef.close(this.changed);
  }
}
