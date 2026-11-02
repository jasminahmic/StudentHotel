import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  LoginCommand,
  LoginCommandDto,
  RefreshTokenCommand,
  RefreshTokenCommandDto,
  LogoutCommand,
  ActivateAccountCommand,
  ChangePasswordCommand,
  GetActivationInfoQueryDto
} from './auth-api.model';

@Injectable({
  providedIn: 'root'
})
export class AuthApiService {
  private readonly baseUrl = `${environment.apiUrl}/api/Auth`;
  private http = inject(HttpClient);

  /**
   * POST /Auth/login
   * Authenticate user and get access/refresh tokens.
   */
  login(payload: LoginCommand): Observable<LoginCommandDto> {
    return this.http.post<LoginCommandDto>(`${this.baseUrl}/login`, payload);
  }

  /**
   * POST /Auth/refresh
   * Refresh access token using refresh token.
   */
  refresh(payload: RefreshTokenCommand): Observable<RefreshTokenCommandDto> {
    return this.http.post<RefreshTokenCommandDto>(`${this.baseUrl}/refresh`, payload);
  }

  /**
   * POST /Auth/logout
   * Invalidate refresh token and logout user.
   */
  logout(payload: LogoutCommand): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/logout`, payload);
  }

  /**
   * GET /Auth/activation-info?token=...
   * Who the activation link belongs to; 404 = link invalid or expired.
   */
  getActivationInfo(token: string): Observable<GetActivationInfoQueryDto> {
    const params = new HttpParams().set('token', token);
    return this.http.get<GetActivationInfoQueryDto>(`${this.baseUrl}/activation-info`, { params });
  }

  /**
   * POST /Auth/activate
   * Sets the password from the activation link; 409 = link invalid or expired.
   */
  activate(payload: ActivateAccountCommand): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/activate`, payload);
  }

  /**
   * POST /Auth/change-password
   * The logged-in user changes their password; 409 'auth.wrong_password' = current password is wrong.
   */
  changePassword(payload: ChangePasswordCommand): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/change-password`, payload);
  }
}
