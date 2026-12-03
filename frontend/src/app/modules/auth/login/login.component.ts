import { Component, OnInit, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';
import { LoginCommand } from '../../../api-services/auth/auth-api.model';
import { CurrentUserService } from '../../../core/services/auth/current-user.service';

@Component({
  selector: 'app-login',
  standalone: false,
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss',
})
export class LoginComponent extends BaseComponent implements OnInit {
  private fb = inject(FormBuilder);
  private auth = inject(AuthFacadeService);
  private router = inject(Router);
  private currentUser = inject(CurrentUserService);
  hidePassword = true;

  // Same rules as LoginCommandValidator on the backend
  form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email, Validators.maxLength(200)]],
    password: ['', [Validators.required, Validators.minLength(6)]],
    rememberMe: [false],
  });

  ngOnInit(): void {
    // Already logged in → go straight to the start page
    if (this.currentUser.isAuthenticated()) {
      this.router.navigateByUrl(this.currentUser.getDefaultRoute());
    }
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    if (this.isLoading) return;

    this.startLoading();

    const { email, password, rememberMe } = this.form.getRawValue();
    const payload: LoginCommand = {
      email: email.trim(),
      password,
      fingerprint: null,
    };

    this.auth.login(payload, rememberMe).subscribe({
      next: () => {
        this.stopLoading();
        this.router.navigateByUrl(this.currentUser.getDefaultRoute());
      },
      error: (err: HttpErrorResponse) => {
        // errorMessage holds a translation key, the template translates it
        const isServerProblem = err.status === 0 || err.status >= 500;
        this.stopLoading(isServerProblem ? 'AUTH.LOGIN.ERROR_SERVER' : 'AUTH.LOGIN.ERROR_INVALID');
      },
    });
  }
}
