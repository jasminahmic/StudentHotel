import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  FreeRoomDto,
  ListContractsRequest,
  ListContractsResponse,
  MoveInCommand,
  MoveOutCommand,
  StudentWithoutRoomDto
} from './contracts-api.models';
import { buildHttpParams } from '../../core/models/build-http-params';

@Injectable({
  providedIn: 'root'
})
export class ContractsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Contracts`;
  private http = inject(HttpClient);

  /**
   * GET /Contracts
   * Paged list of contracts with optional filters.
   */
  list(request?: ListContractsRequest): Observable<ListContractsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListContractsResponse>(this.baseUrl, {
      params,
    });
  }

  /**
   * POST /Contracts
   * Moves a student into a room.
   * @returns ID of the new contract
   */
  moveIn(payload: MoveInCommand): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, payload);
  }

  /**
   * POST /Contracts/{id}/move-out
   * Ends the contract, so the bed is free again.
   */
  moveOut(contractId: number, payload: MoveOutCommand): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${contractId}/move-out`, payload);
  }

  /**
   * GET /Contracts/free-rooms
   * Active rooms with at least one free bed.
   */
  freeRooms(): Observable<FreeRoomDto[]> {
    return this.http.get<FreeRoomDto[]>(`${this.baseUrl}/free-rooms`);
  }

  /**
   * GET /Contracts/students-without-room?search=emir
   * Students who can move in (max 20).
   */
  studentsWithoutRoom(search?: string | null): Observable<StudentWithoutRoomDto[]> {
    let params = new HttpParams();
    if (search?.trim()) {
      params = params.set('search', search.trim());
    }

    return this.http.get<StudentWithoutRoomDto[]>(`${this.baseUrl}/students-without-room`, { params });
  }
}
