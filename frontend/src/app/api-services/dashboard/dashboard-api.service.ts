import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ReceptionDashboardDto } from './dashboard-api.models';

@Injectable({
  providedIn: 'root'
})
export class DashboardApiService {
  private readonly baseUrl = `${environment.apiUrl}/Dashboard`;
  private http = inject(HttpClient);

  /**
   * GET /Dashboard/reception
   * All numbers for the reception start page in one request.
   */
  reception(): Observable<ReceptionDashboardDto> {
    return this.http.get<ReceptionDashboardDto>(`${this.baseUrl}/reception`);
  }
}
