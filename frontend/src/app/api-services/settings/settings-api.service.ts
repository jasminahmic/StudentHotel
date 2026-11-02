import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { GetAppSettingsQueryDto, UpdateAppSettingsCommand } from './settings-api.models';

@Injectable({
  providedIn: 'root'
})
export class SettingsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Settings`;
  private http = inject(HttpClient);

  /**
   * GET /Settings
   * Monthly price and due day (admin and reception).
   */
  get(): Observable<GetAppSettingsQueryDto> {
    return this.http.get<GetAppSettingsQueryDto>(this.baseUrl);
  }

  /**
   * PUT /Settings
   * Admin saves new values; only charges created afterwards use them.
   */
  update(payload: UpdateAppSettingsCommand): Observable<void> {
    return this.http.put<void>(this.baseUrl, payload);
  }
}
