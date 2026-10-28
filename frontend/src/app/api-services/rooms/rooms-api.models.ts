import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

/**
 * Corresponds to: RoomOccupancy.cs (same numbers - the API sends enums as numbers)
 */
export enum RoomOccupancy {
  HasFreeBed = 1,
  Full = 2,
  Empty = 3,
}

/** Occupancy -> translation key */
export const ROOM_OCCUPANCY_KEYS: Record<RoomOccupancy, string> = {
  [RoomOccupancy.HasFreeBed]: 'ROOMS.OCCUPANCY.HAS_FREE_BED',
  [RoomOccupancy.Full]: 'ROOMS.OCCUPANCY.FULL',
  [RoomOccupancy.Empty]: 'ROOMS.OCCUPANCY.EMPTY',
};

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
  occupancy?: RoomOccupancy | null;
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
  /** Beds taken by active contracts */
  occupiedBeds: number;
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
 * Response for GET /Rooms/{id}/details
 * Corresponds to: GetRoomDetailsQueryDto.cs
 */
export interface RoomDetailsDto {
  id: number;
  roomNumber: string;
  floor: number;
  capacity: number;
  hasPrivateBathroom: boolean;
  isActive: boolean;
  note?: string | null;
  freeBeds: number;
  residents: RoomResidentDto[];
  pastContracts: RoomPastContractDto[];
}

/** A student living in the room now (active contract). Corresponds to: RoomResidentDto */
export interface RoomResidentDto {
  contractId: number;
  studentId: number;
  studentName: string;
  studentEmail: string;
  startDate: string;
  plannedEndDate: string;
  note?: string | null;
}

/** An ended contract (room history). Corresponds to: RoomPastContractDto */
export interface RoomPastContractDto {
  contractId: number;
  studentName: string;
  studentEmail: string;
  startDate: string;
  endDate?: string | null;
  endNote?: string | null;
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
