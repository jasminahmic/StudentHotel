import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { JobOverviewDto, ListJobRunsRequest, ListJobRunsResponse, RunJobResultDto } from './jobs-api.models';
import { buildHttpParams } from '../../core/models/build-http-params';

@Injectable({
  providedIn: 'root'
})
export class JobsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Jobs`;
  private http = inject(HttpClient);

  /**
   * GET /Jobs
   * One entry per background job: schedule, running now?, latest run, next run (admin).
   */
  overview(): Observable<JobOverviewDto[]> {
    return this.http.get<JobOverviewDto[]>(this.baseUrl);
  }

  /**
   * GET /Jobs/runs
   * Paged job history with optional filters (admin).
   */
  runs(request?: ListJobRunsRequest): Observable<ListJobRunsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListJobRunsResponse>(`${this.baseUrl}/runs`, {
      params,
    });
  }

  /**
   * POST /Jobs/{key}/run
   * Starts the job now; it keeps running in the background (202 Accepted).
   */
  run(jobKey: string): Observable<RunJobResultDto> {
    return this.http.post<RunJobResultDto>(`${this.baseUrl}/${jobKey}/run`, {});
  }
}
