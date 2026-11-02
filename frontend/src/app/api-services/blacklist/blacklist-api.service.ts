import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  BlacklistCandidateDto,
  CreateBlacklistEntryCommand,
  GetBlacklistEntryByIdQueryDto,
  LiftBlacklistEntryCommand,
  ListBlacklistEntriesRequest,
  ListBlacklistEntriesResponse,
  UpdateBlacklistEntryCommand
} from './blacklist-api.models';
import { buildHttpParams } from '../../core/models/build-http-params';

/**
 * Blacklist: reception and admin. Only admin may delete (the backend checks it).
 */
@Injectable({
  providedIn: 'root'
})
export class BlacklistApiService {
  private readonly baseUrl = `${environment.apiUrl}/Blacklist`;
  private http = inject(HttpClient);

  /**
   * GET /Blacklist
   * Paged list with optional filters.
   */
  list(request?: ListBlacklistEntriesRequest): Observable<ListBlacklistEntriesResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListBlacklistEntriesResponse>(this.baseUrl, {
      params,
    });
  }

  /**
   * GET /Blacklist/{id}
   */
  getById(id: number): Observable<GetBlacklistEntryByIdQueryDto> {
    return this.http.get<GetBlacklistEntryByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  /**
   * GET /Blacklist/candidates?search=...
   * Students who are not on the blacklist (autocomplete on the add form).
   */
  candidates(search?: string | null): Observable<BlacklistCandidateDto[]> {
    let params = new HttpParams();
    if (search?.trim()) {
      params = params.set('search', search.trim());
    }

    return this.http.get<BlacklistCandidateDto[]>(`${this.baseUrl}/candidates`, { params });
  }

  /**
   * POST /Blacklist
   */
  create(payload: CreateBlacklistEntryCommand): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, payload);
  }

  /**
   * PUT /Blacklist/{id}
   */
  update(id: number, payload: UpdateBlacklistEntryCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  /**
   * POST /Blacklist/{id}/lift
   * Takes the student off the blacklist; the entry stays as history.
   */
  lift(id: number, payload: LiftBlacklistEntryCommand): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${id}/lift`, payload);
  }

  /**
   * DELETE /Blacklist/{id}
   * Admin only: removes an entry added by mistake.
   */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
