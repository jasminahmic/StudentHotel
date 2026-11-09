import { Injectable, inject, signal, computed } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, of, tap, catchError, map } from 'rxjs';
import { jwtDecode } from 'jwt-decode';

import { AuthApiService } from '../../../api-services/auth/auth-api.service';
import {
  LoginCommand,
  LoginCommandDto,
  LogoutCommand,
  RefreshTokenCommand,
  RefreshTokenCommandDto,
} from '../../../api-services/auth/auth-api.model';

import { AuthStorageService } from './auth-storage.service';
import { CurrentUserDto } from './current-user.dto';
import { JwtPayloadDto } from './jwt-payload.dto';
import { API_CACHE_STORE, offlineDb } from '../offline/offline-db';

/**
 * Main auth service (facade).
 * - talks to AuthApiService (HTTP)
 * - talks to AuthStorageService (localStorage / sessionStorage)
 * - decodes the JWT and keeps the CurrentUser as a signal
 *
 * Used in:
 * - the interceptor (getAccessToken, refresh)
 * - the guards (isAuthenticated, roles)
 * - components (login, logout, toolbar)
 */
@Injectable({ providedIn: 'root' })
export class AuthFacadeService {
  private api = inject(AuthApiService);
  private storage = inject(AuthStorageService);
  private router = inject(Router);

  // === REACTIVE STATE: current user ===

  private _currentUser = signal<CurrentUserDto | null>(null);

  /** Read-only signal for the UI - read it as auth.currentUser() */
  currentUser = this._currentUser.asReadonly();

  /** Computed signals based on the current user */
  isAuthenticated = computed(() => !!this._currentUser());
  isAdmin = computed(() => this._currentUser()?.isAdmin ?? false);
  isReceptionist = computed(() => this._currentUser()?.isReceptionist ?? false);
  isStudent = computed(() => this._currentUser()?.isStudent ?? false);
  isKitchenStaff = computed(() => this._currentUser()?.isKitchenStaff ?? false);

  constructor() {
    // try to restore the user from an existing access token
    this.initializeFromToken();
  }

  // =========================================================
  // PUBLIC API
  // =========================================================

  /**
   * Logs the user in (email + password).
   * Saves the tokens, decodes the JWT and fills the current user state.
   * rememberMe = true → the tokens stay after the browser is closed.
   */
  login(payload: LoginCommand, rememberMe = false): Observable<void> {
    return this.api.login(payload).pipe(
      tap((response: LoginCommandDto) => {
        this.storage.saveLogin(response, rememberMe); // access + refresh + expiry
        this.decodeAndSetUser(response.accessToken); // fill _currentUser
      }),
      map(() => void 0)
    );
  }

  /**
   * Logs the user out:
   * - clears the state and tokens locally
   * - tries to invalidate the refresh token on the server (errors are ignored)
   */
  logout(): Observable<void> {
    const refreshToken = this.storage.getRefreshToken();

    // 1) clear locally (optimistic logout)
    this.clearUserState();

    // Data saved for offline use must not stay for the next user (story #18).
    // Changes waiting to sync are kept (OfflineQueueService): they are sent when this user logs in again.
    offlineDb.clear(API_CACHE_STORE).catch(() => undefined);

    // 2) no refresh token → no API call
    if (!refreshToken) {
      return of(void 0);
    }

    const payload: LogoutCommand = { refreshToken };

    // 3) try the server-side logout, ignore errors
    return this.api.logout(payload).pipe(catchError(() => of(void 0)));
  }

  /**
   * Gets a new access token with the refresh token.
   * Called by the interceptor when it gets a 401.
   */
  refresh(payload: RefreshTokenCommand): Observable<RefreshTokenCommandDto> {
    return this.api.refresh(payload).pipe(
      tap((response: RefreshTokenCommandDto) => {
        this.storage.saveRefresh(response);           // save the new tokens
        this.decodeAndSetUser(response.accessToken);  // update the current user
      })
    );
  }

  /**
   * For guards/interceptors - clears the auth state and goes to /auth/login.
   */
  redirectToLogin(): void {
    this.clearUserState();
    this.router.navigate(['/auth/login']);
  }

  // =========================================================
  // GETTERS FOR THE INTERCEPTOR
  // =========================================================

  /**
   * Access token for the Authorization header.
   */
  getAccessToken(): string | null {
    return this.storage.getAccessToken();
  }

  /**
   * Refresh token for the refresh call.
   */
  getRefreshToken(): string | null {
    return this.storage.getRefreshToken();
  }

  // =========================================================
  // PRIVATE HELPERS
  // =========================================================

  /**
   * On app start (constructor) - try to restore the state from an existing token.
   */
  private initializeFromToken(): void {
    const token = this.storage.getAccessToken();
    if (token) {
      this.decodeAndSetUser(token);
    }
  }

  /**
   * Decode the JWT and set the current user state.
   */
  private decodeAndSetUser(token: string): void {
    try {
      const payload = jwtDecode<JwtPayloadDto>(token);

      const user: CurrentUserDto = {
        userId: Number(payload.sub),
        email: payload.email,
        isAdmin: payload.is_admin === 'true',
        isReceptionist: payload.is_receptionist === 'true',
        isStudent: payload.is_student === 'true',
        isKitchenStaff: payload.is_kitchen_staff === 'true',
        tokenVersion: Number(payload.ver),
      };

      this._currentUser.set(user);
    } catch (error) {
      console.error('Failed to decode JWT token:', error);
      this._currentUser.set(null);
    }
  }

  /**
   * Clear the user state and all tokens from storage.
   */
  private clearUserState(): void {
    this._currentUser.set(null);
    this.storage.clear();
  }
}
