import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

// === QUERIES (READ) ===

/**
 * Query parameters for GET /Rooms
 * Corresponds to: ListRoomsQuery.cs
 * A filter left null is not sent, so the backend does not apply it.
 */
export class ListRoomsRequest extends BasePagedQuery {
  search?: string | null;
  floor?: number | null;
  capacity?: number | null;
  hasPrivateBathroom?: boolean | null;
  isActive?: boolean | null;
}

/**
 * Response item for GET /Rooms
 * Corresponds to: ListRoomsQueryDto.cs
 */
export interface ListRoomsQueryDto {
  id: number;
  roomNumber: string;
  floor: number;
  capacity: number;
  hasPrivateBathroom: boolean;
  isActive: boolean;
}

/**
 * Response for GET /Rooms/{id}
 * Corresponds to: GetRoomByIdQueryDto.cs
 */
export interface GetRoomByIdQueryDto {
  id: number;
  roomNumber: string;
  floor: number;
  capacity: number;
  hasPrivateBathroom: boolean;
  isActive: boolean;
  note?: string | null;
}

/**
 * Paged response for GET /Rooms
 */
export type ListRoomsResponse = PageResult<ListRoomsQueryDto>;

// === COMMANDS (WRITE) ===

/**
 * Command for POST /Rooms and PUT /Rooms/{id}
 * Corresponds to: CreateRoomCommand.cs / UpdateRoomCommand.cs (same fields)
 */
export interface UpsertRoomCommand {
  roomNumber: string;
  floor: number;
  capacity: number;
  hasPrivateBathroom: boolean;
  isActive: boolean;
  note?: string | null;
}
