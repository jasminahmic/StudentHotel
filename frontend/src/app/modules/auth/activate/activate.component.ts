import { Component, OnInit, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { AbstractControl, FormBuilder, ValidationErrors, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { AuthApiService } from '../../../api-services/auth/auth-api.service';
import { GetActivationInfoQueryDto } from '../../../api-services/auth/auth-api.model';

/**
 * Same rules as StudentHotelUserEntity.Constraints / ActivateAccountCommandValidator.
 */
const PASSWORD_RULES = {
  minLength: 8,
  maxLength: 100,
  pattern: /^(?=.*[A-Za-z])(?=.*\d).+$/, // at least one letter and one digit
};

/** Form-level validator: "repeat password" must equal "password". */
function passwordsMatch(group: AbstractControl): ValidationErrors | null {
  const password = group.get('password')?.value;
  const confirm = group.get('confirmPassword')?.value;
  return password && confirm && password !== confirm ? { passwordMismatch: true } : null;
}

/**
 * /auth/activate?token=...  – the link from the activation e-mail.
 * 1) checks the link, 2) the user sets a password, 3) the user goes to login.
 */
@Component({
  selector: 'app-activate',
  standalone: false,
  templateUrl: './activate.component.html',
  // Same page design as login
  styleUrls: ['../login/login.component.scss', './activate.component.scss'],
})
export class ActivateComponent extends BaseComponent implements OnInit {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private authApi = inject(AuthApiService);

  state: 'checking' | 'invalid' | 'form' | 'done' = 'checking';
  info: GetActivationInfoQueryDto | null = null;
  hidePassword = true;
  readonly rules = PASSWORD_RULES;

  private token = '';

  form = this.fb.nonNullable.group(
    {
      password: [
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
    { validators: passwordsMatch }
  );

  ngOnInit(): void {
    this.token = this.route.snapshot.queryParamMap.get('token') ?? '';
    if (!this.token) {
      this.state = 'invalid';
      return;
    }

    // Check the link first, so nobody types a password for an expired link
    this.authApi.getActivationInfo(this.token).subscribe({
      next: (info) => {
        this.info = info;
        this.state = 'form';
      },
      error: () => (this.state = 'invalid'),
    });
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    if (this.isLoading) return;

    this.startLoading();

    this.authApi.activate({ token: this.token, password: this.form.getRawValue().password }).subscribe({
      next: () => {
        this.stopLoading();
        this.state = 'done';
      },
      error: (err: HttpErrorResponse) => {
        // 409 = link used or expired in the meantime
        if (err.status === 409) {
          this.stopLoading();
          this.state = 'invalid';
          return;
        }
        // errorMessage holds a translation key, the template translates it
        this.stopLoading('AUTH.ACTIVATE.ERROR_SERVER');
      },
    });
  }
}
