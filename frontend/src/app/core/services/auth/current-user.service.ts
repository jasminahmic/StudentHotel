// src/app/core/services/auth/current-user.service.ts
import { Injectable, inject, computed } from '@angular/core';
import { AuthFacadeService } from './auth-facade.service';

@Injectable({ providedIn: 'root' })
export class CurrentUserService {
  private auth = inject(AuthFacadeService);

  /** Signal koji UI može čitati (readonly) */
  currentUser = computed(() => this.auth.currentUser());

  isAuthenticated = computed(() => this.auth.isAuthenticated());
  isAdmin = computed(() => this.auth.isAdmin());
  isReceptionist = computed(() => this.auth.isReceptionist());
  isStudent = computed(() => this.auth.isStudent());
  isKitchenStaff = computed(() => this.auth.isKitchenStaff());

  get snapshot() {
    return this.auth.currentUser();
  }

  /**
   * Start page for the logged-in user.
   * Order matters when a user has more than one role: admin > reception > kitchen > student.
   */
  getDefaultRoute(): string {
    const user = this.snapshot;
    if (!user) return '/auth/login';

    if (user.isAdmin) return '/admin';
    if (user.isReceptionist) return '/reception';
    if (user.isKitchenStaff) return '/kitchen';
    if (user.isStudent) return '/student';
    return '/';
  }
}
