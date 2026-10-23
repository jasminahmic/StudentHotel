import { Injectable } from '@angular/core';
import {
  LoginCommandDto,
  RefreshTokenCommandDto
} from '../../../api-services/auth/auth-api.model';

/**
 * Low-level service for managing auth tokens in browser storage.
 * Should not be used directly in components - use AuthFacadeService instead.
 *
 * "Remember me" checked   → localStorage (user stays logged in after closing the browser)
 * "Remember me" unchecked → sessionStorage (tokens are gone when the browser is closed)
 */
@Injectable({
  providedIn: 'root'
})
export class AuthStorageService {
  private readonly ACCESS_TOKEN_KEY = 'accessToken';
  private readonly REFRESH_TOKEN_KEY = 'refreshToken';
  private readonly ACCESS_EXPIRES_KEY = 'accessTokenExpiresAtUtc';
  private readonly REFRESH_EXPIRES_KEY = 'refreshTokenExpiresAtUtc';

  /**
   * Save login response.
   */
  saveLogin(response: LoginCommandDto, rememberMe: boolean): void {
    this.clear();
    const storage = rememberMe ? localStorage : sessionStorage;
    storage.setItem(this.ACCESS_TOKEN_KEY, response.accessToken);
    storage.setItem(this.REFRESH_TOKEN_KEY, response.refreshToken);
    // Login returns the refresh token expiry
    storage.setItem(this.REFRESH_EXPIRES_KEY, response.expiresAtUtc);
  }

  /**
   * Save refresh response into the same storage that was chosen at login.
   */
  saveRefresh(response: RefreshTokenCommandDto): void {
    const storage = this.activeStorage();
    storage.setItem(this.ACCESS_TOKEN_KEY, response.accessToken);
    storage.setItem(this.REFRESH_TOKEN_KEY, response.refreshToken);
    storage.setItem(this.ACCESS_EXPIRES_KEY, response.accessTokenExpiresAtUtc);
    storage.setItem(this.REFRESH_EXPIRES_KEY, response.refreshTokenExpiresAtUtc);
  }

  /**
   * Clear all auth data from both storages.
   */
  clear(): void {
    for (const storage of [localStorage, sessionStorage]) {
      storage.removeItem(this.ACCESS_TOKEN_KEY);
      storage.removeItem(this.REFRESH_TOKEN_KEY);
      storage.removeItem(this.ACCESS_EXPIRES_KEY);
      storage.removeItem(this.REFRESH_EXPIRES_KEY);
    }
  }

  /**
   * Get access token.
   */
  getAccessToken(): string | null {
    return this.activeStorage().getItem(this.ACCESS_TOKEN_KEY);
  }

  /**
   * Get refresh token.
   */
  getRefreshToken(): string | null {
    return this.activeStorage().getItem(this.REFRESH_TOKEN_KEY);
  }

  /**
   * Check if user has access token.
   */
  hasToken(): boolean {
    return !!this.getAccessToken();
  }

  /**
   * The storage that currently holds the tokens (sessionStorage wins if both have them).
   */
  private activeStorage(): Storage {
    return sessionStorage.getItem(this.REFRESH_TOKEN_KEY) ? sessionStorage : localStorage;
  }
}
