import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ListUsersRequest,
  ListUsersResponse,
  GetUserByIdQueryDto,
  UpsertUserCommand,
  CreateUserCommandDto
} from './users-api.models';
import { buildHttpParams } from '../../core/models/build-http-params';

@Injectable({
  providedIn: 'root'
})
export class UsersApiService {
  private readonly baseUrl = `${environment.apiUrl}/Users`;
  private http = inject(HttpClient);

  /**
   * GET /Users
   * Paged list of users with optional filters.
   */
  list(request?: ListUsersRequest): Observable<ListUsersResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListUsersResponse>(this.baseUrl, {
      params,
    });
  }

  /**
   * GET /Users/{id}
   */
  getById(id: number): Observable<GetUserByIdQueryDto> {
    return this.http.get<GetUserByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  /**
   * POST /Users
   * The backend also sends the activation e-mail.
   */
  create(payload: UpsertUserCommand): Observable<CreateUserCommandDto> {
    return this.http.post<CreateUserCommandDto>(this.baseUrl, payload);
  }

  /**
   * PUT /Users/{id}
   */
  update(id: number, payload: UpsertUserCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  /**
   * DELETE /Users/{id}
   */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  /**
   * POST /Users/{id}/resend-activation
   * New activation e-mail; the old link stops working.
   */
  resendActivation(id: number): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${id}/resend-activation`, {});
  }

  /**
   * GET /Users/email-exists?email=ana@x.com&excludeId=5
   * Used by the async validator on the user form.
   */
  emailExists(email: string, excludeId?: number | null): Observable<boolean> {
    let params = new HttpParams().set('email', email);
    if (excludeId) {
      params = params.set('excludeId', excludeId);
    }

    return this.http.get<boolean>(`${this.baseUrl}/email-exists`, { params });
  }
}
