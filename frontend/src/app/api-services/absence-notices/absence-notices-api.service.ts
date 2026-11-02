import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CreateAbsenceNoticeCommand,
  ListAbsenceNoticesRequest,
  ListAbsenceNoticesResponse,
  ListMyAbsenceNoticesRequest,
  ListMyAbsenceNoticesResponse
} from './absence-notices-api.models';
import { buildHttpParams } from '../../core/models/build-http-params';

@Injectable({
  providedIn: 'root'
})
export class AbsenceNoticesApiService {
  private readonly baseUrl = `${environment.apiUrl}/AbsenceNotices`;
  private http = inject(HttpClient);

  /**
   * POST /AbsenceNotices
   * Student: reports an absence.
   */
  create(payload: CreateAbsenceNoticeCommand): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, payload);
  }

  /**
   * POST /AbsenceNotices/{id}/end
   * Student: "I'm back" while away, or "Cancel" before leaving.
   */
  end(id: number): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${id}/end`, {});
  }

  /**
   * GET /AbsenceNotices/my
   * Student: their own notices.
   */
  my(request?: ListMyAbsenceNoticesRequest): Observable<ListMyAbsenceNoticesResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListMyAbsenceNoticesResponse>(`${this.baseUrl}/my`, {
      params,
    });
  }

  /**
   * GET /AbsenceNotices
   * Reception and admin: who is away, with optional filters.
   */
  list(request?: ListAbsenceNoticesRequest): Observable<ListAbsenceNoticesResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListAbsenceNoticesResponse>(this.baseUrl, {
      params,
    });
  }
}
