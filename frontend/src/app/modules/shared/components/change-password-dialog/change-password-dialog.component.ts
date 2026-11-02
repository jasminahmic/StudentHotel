import { Component, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { AbstractControl, FormBuilder, ValidationErrors, Validators } from '@angular/forms';
import { MatDialogRef } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { BaseComponent } from '../../../../core/components/base-classes/base-component';
import { AuthApiService } from '../../../../api-services/auth/auth-api.service';
import { PASSWORD_RULES } from '../../../../api-services/auth/auth-api.model';
import { AuthFacadeService } from '../../../../core/services/auth/auth-facade.service';
import { ToasterService } from '../../../../core/services/toaster.service';

/** Form-level validators: new password = repeated password, and different from the current one. */
function passwordChecks(group: AbstractControl): ValidationErrors | null {
  const current = group.get('currentPassword')?.value;
  const password = group.get('newPassword')?.value;
  const confirm = group.get('confirmPassword')?.value;

  const errors: ValidationErrors = {};
  if (password && confirm && password !== confirm) errors['passwordMismatch'] = true;
  if (password && current && password === current) errors['sameAsCurrent'] = true;
  return Object.keys(errors).length ? errors : null;
}

/**
 * "Change password" for every role, opened from the user menu in the top bar.
 * This browser stays logged in; other devices are logged out (backend revokes their refresh tokens).
 */
@Component({
  selector: 'app-change-password-dialog',
  standalone: false,
  templateUrl: './change-password-dialog.component.html',
  styleUrl: './change-password-dialog.component.scss'
})
export class ChangePasswordDialogComponent extends BaseComponent {
  private dialogRef = inject(MatDialogRef<ChangePasswordDialogComponent, boolean>);
  private fb = inject(FormBuilder);
  private authApi = inject(AuthApiService);
  private auth = inject(AuthFacadeService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  readonly rules = PASSWORD_RULES;
  hidePasswords = true;

  form = this.fb.nonNullable.group(
    {
      currentPassword: ['', [Validators.required, Validators.maxLength(PASSWORD_RULES.maxLength)]],
      newPassword: [
        '',
        [
          Validators.required,
          Validators.minLength(PASSWORD_RULES.minLength),
          Validators.maxLength(PASSWORD_RULES.maxLength),
          Validators.pattern(PASSWORD_RULES.pattern),
        ],
      ],
      confirmPassword: ['', [Validators.required]],
    },
    { validators: passwordChecks }
  );

  /** Translation key + params of the first error of the "new password" field, or null. */
  get newPasswordError(): { key: string; params?: any } | null {
    const c = this.form.controls.newPassword;
    if (!c.touched) return null;
    if (c.hasError('required')) return { key: 'VALIDATION.REQUIRED' };
    if (c.hasError('minlength')) return { key: 'VALIDATION.MIN_LENGTH', params: { min: this.rules.minLength } };
    if (c.hasError('maxlength')) return { key: 'VALIDATION.MAX_LENGTH', params: { max: this.rules.maxLength } };
    if (c.hasError('pattern')) return { key: 'AUTH.ACTIVATE.PASSWORD_PATTERN' };
    return null;
  }

  onSubmit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.isLoading) {
      return;
    }

    this.startLoading();
    const v = this.form.getRawValue();

    this.authApi
      .changePassword({
        currentPassword: v.currentPassword,
        newPassword: v.newPassword,
        refreshToken: this.auth.getRefreshToken(),
      })
      .subscribe({
        next: () => {
          this.stopLoading();
          this.toaster.success(this.translate.instant('ACCOUNT.CHANGE_PASSWORD.SUCCESS'));
          this.dialogRef.close(true);
        },
        error: (err: HttpErrorResponse) => {
          if (err.status === 409 && err.error?.code === 'auth.wrong_password') {
            this.form.controls.currentPassword.setErrors({ wrongPassword: true });
            this.stopLoading(this.translate.instant('ACCOUNT.CHANGE_PASSWORD.WRONG_CURRENT'));
            return;
          }
          this.stopLoading(this.translate.instant('ACCOUNT.CHANGE_PASSWORD.ERROR'));
          console.error('Change password error:', err);
        },
      });
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
