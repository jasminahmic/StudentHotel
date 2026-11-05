import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { Router } from '@angular/router';
import { trigger, transition, style, animate } from '@angular/animations';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';

/** How long the "logged out" page stays before it opens the login page. */
const REDIRECT_SECONDS = 3;

@Component({
  selector: 'app-logout',
  standalone: false,
  templateUrl: './logout.component.html',
  // Base look comes from the login page, like the activate page
  styleUrls: ['../login/login.component.scss', './logout.component.scss'],
  animations: [
    trigger('fadeInUp', [
      transition(':enter', [
        style({ opacity: 0, transform: 'translateY(10px)' }),
        animate('400ms ease-out', style({ opacity: 1, transform: 'translateY(0)' })),
      ]),
    ]),
  ],
})
export class LogoutComponent implements OnInit, OnDestroy {
  private router = inject(Router);
  private auth = inject(AuthFacadeService);
  private intervalId?: ReturnType<typeof setInterval>;

  state: 'loggingOut' | 'done' = 'loggingOut';
  countdownSeconds = REDIRECT_SECONDS;

  /** How full the countdown bar is (0-100). */
  get progressPercent(): number {
    return ((REDIRECT_SECONDS - this.countdownSeconds) / REDIRECT_SECONDS) * 100;
  }

  ngOnInit(): void {
    // Call logout (handles API call + clears state)
    this.auth.logout().subscribe({
      next: () => this.startCountdown(),
      error: () => this.startCountdown(), // Even if API fails, local state is cleared
    });
  }

  ngOnDestroy(): void {
    // The user can leave earlier with a button; then the timer must not redirect again
    this.stopCountdown();
  }

  private startCountdown(): void {
    this.state = 'done';
    this.intervalId = setInterval(() => {
      this.countdownSeconds--;

      if (this.countdownSeconds <= 0) {
        this.stopCountdown();
        this.router.navigate(['/auth/login']);
      }
    }, 1000);
  }

  private stopCountdown(): void {
    if (this.intervalId) {
      clearInterval(this.intervalId);
      this.intervalId = undefined;
    }
  }
}
