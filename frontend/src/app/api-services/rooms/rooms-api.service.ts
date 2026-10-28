import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ListRoomsRequest,
  ListRoomsResponse,
  GetRoomByIdQueryDto,
  RoomDetailsDto,
  UpsertRoomCommand
} from './rooms-api.models';
import { buildHttpParams } from '../../core/models/build-http-params';

@Injectable({
  providedIn: 'root'
})
export class RoomsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Rooms`;
  private http = inject(HttpClient);

  /**
   * GET /Rooms
   * Paged list of rooms with optional filters.
   */
  list(request?: ListRoomsRequest): Observable<ListRoomsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListRoomsResponse>(this.baseUrl, {
      params,
    });
  }

  /**
   * GET /Rooms/{id}
   */
  getById(id: number): Observable<GetRoomByIdQueryDto> {
    return this.http.get<GetRoomByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  /**
   * GET /Rooms/{id}/details
   * Room with the students living in it and its latest past contracts.
   */
  details(id: number): Observable<RoomDetailsDto> {
    return this.http.get<RoomDetailsDto>(`${this.baseUrl}/${id}/details`);
  }

  /**
   * POST /Rooms
   * @returns ID of the newly created room
   */
  create(payload: UpsertRoomCommand): Observable<number> {
    return this.http.post<number>(this.baseUrl, payload);
  }

  /**
   * PUT /Rooms/{id}
   */
  update(id: number, payload: UpsertRoomCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  /**
   * DELETE /Rooms/{id}
   */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  /**
   * GET /Rooms/room-number-exists?roomNumber=101&excludeId=5
   * Used by the async validator on the room form.
   */
  roomNumberExists(roomNumber: string, excludeId?: number | null): Observable<boolean> {
    let params = new HttpParams().set('roomNumber', roomNumber);
    if (excludeId) {
      params = params.set('excludeId', excludeId);
    }

    return this.http.get<boolean>(`${this.baseUrl}/room-number-exists`, { params });
  }
}
