import { Component, inject, OnInit } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, Validators } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { BaseFormComponent } from '../../../core/components/base-classes/base-form-component';
import { SettingsApiService } from '../../../api-services/settings/settings-api.service';
import { GetAppSettingsQueryDto, SETTINGS_CONSTRAINTS } from '../../../api-services/settings/settings-api.models';
import { ToasterService } from '../../../core/services/toaster.service';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { ChangePasswordDialogComponent } from '../../shared/components/change-password-dialog/change-password-dialog.component';

/** Money: a number with at most 2 decimals (same as the backend's decimal(18,2)). */
const PRICE_PATTERN = /^\d+([.,]\d{1,2})?$/;

/**
 * /admin/settings – hotel settings (monthly price, due day) and the admin's own password.
 * There is only one settings row, so the form is always in "edit" mode.
 */
@Component({
  selector: 'app-admin-settings',
  standalone: false,
  templateUrl: './admin-settings.component.html',
  styleUrl: './admin-settings.component.scss',
})
export class AdminSettingsComponent extends BaseFormComponent<GetAppSettingsQueryDto> implements OnInit {
  private api = inject(SettingsApiService);
  private fb = inject(FormBuilder);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private dialogHelper = inject(DialogHelperService);
  private dialog = inject(MatDialog);

  readonly limits = SETTINGS_CONSTRAINTS;

  ngOnInit(): void {
    this.form = this.fb.group({
      monthlyPrice: [null, [
        Validators.required,
        Validators.min(SETTINGS_CONSTRAINTS.monthlyPriceMin),
        Validators.max(SETTINGS_CONSTRAINTS.monthlyPriceMax),
        Validators.pattern(PRICE_PATTERN),
      ]],
      dueDay: [null, [
        Validators.required,
        Validators.min(SETTINGS_CONSTRAINTS.dueDayMin),
        Validators.max(SETTINGS_CONSTRAINTS.dueDayMax),
        Validators.pattern(/^\d+$/),
      ]],
    });

    this.initForm(true);
  }

  protected loadData(): void {
    this.startLoading();

    this.api.get().subscribe({
      next: (settings) => {
        this.model = settings;
        this.form.reset({ monthlyPrice: settings.monthlyPrice, dueDay: settings.dueDay });
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('SETTINGS.ERROR_LOAD'));
        console.error('Load settings error:', err);
      },
    });
  }

  /** Translation key + params of the first error of a touched control, or null. */
  getError(controlName: string): { key: string; params?: any } | null {
    const control = this.form.get(controlName);
    if (!control?.errors || !control.touched) {
      return null;
    }

    const e = control.errors;
    if (e['required']) return { key: 'VALIDATION.REQUIRED' };
    if (e['min']) return { key: 'VALIDATION.MIN_VALUE', params: { min: e['min'].min } };
    if (e['max']) return { key: 'VALIDATION.MAX_VALUE', params: { max: e['max'].max } };
    if (e['pattern']) {
      return { key: controlName === 'dueDay' ? 'VALIDATION.INTEGER' : 'SETTINGS.FORM.PRICE_DECIMALS' };
    }
    return { key: 'VALIDATION.CUSTOM' };
  }

  /** The price changes what students pay, so the admin confirms it first. */
  protected save(): void {
    if (this.form.invalid || this.isLoading) {
      return;
    }

    const monthlyPrice = Number(String(this.form.value.monthlyPrice).replace(',', '.'));
    const dueDay = Number(this.form.value.dueDay);

    this.dialogHelper
      .confirm('SETTINGS.CONFIRM.TITLE', 'SETTINGS.CONFIRM.MESSAGE', { price: monthlyPrice.toFixed(2), dueDay }, 'settings')
      .subscribe((result) => {
        if (result?.button !== DialogButton.YES) {
          return;
        }

        this.startLoading();
        this.api.update({ monthlyPrice, dueDay }).subscribe({
          next: () => {
            this.toaster.success(this.translate.instant('SETTINGS.SUCCESS'));
            this.loadData(); // shows the saved values and the new "last changed" date
          },
          error: (err: HttpErrorResponse) => {
            this.stopLoading(this.translate.instant('SETTINGS.ERROR_SAVE'));
            console.error('Save settings error:', err);
          },
        });
      });
  }

  /** Undo unsaved edits: back to the values from the server. */
  onReset(): void {
    if (this.model) {
      this.form.reset({ monthlyPrice: this.model.monthlyPrice, dueDay: this.model.dueDay });
    }
  }

  onChangePassword(): void {
    this.dialog.open(ChangePasswordDialogComponent, { width: '460px', maxWidth: '95vw' });
  }
}
