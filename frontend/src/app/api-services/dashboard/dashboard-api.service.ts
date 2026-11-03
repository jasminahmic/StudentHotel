import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { DashboardChartsDto, ReceptionDashboardDto } from './dashboard-api.models';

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

  /**
   * GET /Dashboard/charts?months=6
   * Data for the dashboard charts: the last `months` months (3-12), ending with this month.
   */
  charts(months: number): Observable<DashboardChartsDto> {
    const params = new HttpParams().set('months', months);
    return this.http.get<DashboardChartsDto>(`${this.baseUrl}/charts`, { params });
  }
}
