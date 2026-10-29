import { Component, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { BaseComponent } from '../../../../core/components/base-classes/base-component';
import { MonthlyChargesApiService } from '../../../../api-services/monthly-charges/monthly-charges-api.service';
import {
  CHARGE_MAX_MONTHS_AHEAD,
  chargeYearOptions,
  GenerateMonthlyChargesCommand
} from '../../../../api-services/monthly-charges/monthly-charges-api.models';
import { ToasterService } from '../../../../core/services/toaster.service';

/** Backend business-rule codes -> translation key of the message shown in the dialog. */
const RULE_ERROR_KEYS: Record<string, string> = {
  'charges.settings_missing': 'CHARGES.ERRORS.SETTINGS_MISSING',
};

/**
 * Generate dialog: pick a month, then create one charge for every student who lived
 * in a room that month. Running it twice is safe: existing charges are skipped.
 * Closes with the generated month (the list then shows it), or undefined on cancel.
 */
@Component({
  selector: 'app-generate-charges-dialog',
  standalone: false,
  templateUrl: './generate-charges-dialog.component.html',
  styleUrl: './generate-charges-dialog.component.scss'
})
export class GenerateChargesDialogComponent extends BaseComponent {
  private initial = inject<GenerateMonthlyChargesCommand>(MAT_DIALOG_DATA);
  private dialogRef = inject(MatDialogRef<GenerateChargesDialogComponent, GenerateMonthlyChargesCommand>);
  private api = inject(MonthlyChargesApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  year = this.initial.year;
  month = this.initial.month;

  months = Array.from({ length: 12 }, (_, i) => i + 1);
  years = chargeYearOptions();

  /** Same rule as GenerateMonthlyChargesCommandValidator: at most one month ahead. */
  get isTooFarAhead(): boolean {
    const today = new Date();
    const latest = new Date(today.getFullYear(), today.getMonth() + CHARGE_MAX_MONTHS_AHEAD, 1);
    return new Date(this.year, this.month - 1, 1) > latest;
  }

  onConfirm(): void {
    if (this.isTooFarAhead || this.isLoading) {
      return;
    }

    this.startLoading();

    const command: GenerateMonthlyChargesCommand = { year: this.year, month: this.month };
    const period = `${this.translate.instant('CHARGES.MONTHS.' + this.month)} ${this.year}`;

    this.api.generate(command).subscribe({
      next: (result) => {
        this.stopLoading();
        this.toaster.success(this.translate.instant('CHARGES.GENERATE_FORM.SUCCESS', {
          period,
          created: result.created,
          skipped: result.skipped
        }));
        this.dialogRef.close(command);
      },
      error: (err: HttpErrorResponse) => this.handleError(err)
    });
  }

  /** 409 = a rule on the backend failed; show why instead of a general error. */
  private handleError(err: HttpErrorResponse): void {
    const code: string | undefined = err.error?.code;
    const ruleKey = code ? RULE_ERROR_KEYS[code] : undefined;

    if (err.status === 409 && ruleKey) {
      this.stopLoading(this.translate.instant(ruleKey));
      return;
    }

    this.stopLoading(this.translate.instant('CHARGES.GENERATE_FORM.ERROR_SAVE'));
    console.error('Generate charges error:', err);
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
