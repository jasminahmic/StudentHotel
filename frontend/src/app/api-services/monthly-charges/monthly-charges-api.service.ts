import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  GenerateMonthlyChargesCommand,
  GenerateMonthlyChargesResultDto,
  ListMonthlyChargesRequest,
  ListMonthlyChargesResponse,
  ListMyChargesRequest,
  ListMyChargesResponse,
  MyChargesSummaryDto
} from './monthly-charges-api.models';
import { buildHttpParams } from '../../core/models/build-http-params';

@Injectable({
  providedIn: 'root'
})
export class MonthlyChargesApiService {
  private readonly baseUrl = `${environment.apiUrl}/MonthlyCharges`;
  private http = inject(HttpClient);

  /**
   * GET /MonthlyCharges
   * Paged list of all charges with optional filters (reception and admin).
   */
  list(request?: ListMonthlyChargesRequest): Observable<ListMonthlyChargesResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListMonthlyChargesResponse>(this.baseUrl, {
      params,
    });
  }

  /**
   * POST /MonthlyCharges/generate
   * Creates the charges for one month; contracts that already have one are skipped.
   */
  generate(payload: GenerateMonthlyChargesCommand): Observable<GenerateMonthlyChargesResultDto> {
    return this.http.post<GenerateMonthlyChargesResultDto>(`${this.baseUrl}/generate`, payload);
  }

  /**
   * GET /MonthlyCharges/my
   * The logged-in student's own charges.
   */
  my(request?: ListMyChargesRequest): Observable<ListMyChargesResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListMyChargesResponse>(`${this.baseUrl}/my`, {
      params,
    });
  }

  /**
   * GET /MonthlyCharges/my/summary
   * How many charges and how much the logged-in student still owes.
   */
  mySummary(): Observable<MyChargesSummaryDto> {
    return this.http.get<MyChargesSummaryDto>(`${this.baseUrl}/my/summary`);
  }
}
