import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

/**
 * Corresponds to: ContractStatus.cs (same numbers - the API sends enums as numbers)
 */
export enum ContractStatus {
  Active = 1,
  Ended = 2,
}

/** Status -> translation key */
export const CONTRACT_STATUS_KEYS: Record<ContractStatus, string> = {
  [ContractStatus.Active]: 'CONTRACTS.STATUS.ACTIVE',
  [ContractStatus.Ended]: 'CONTRACTS.STATUS.ENDED',
};

// === QUERIES (READ) ===

/**
 * Query parameters for GET /Contracts
 * Corresponds to: ListContractsQuery.cs
 * A filter left null is not sent, so the backend does not apply it.
 */
export class ListContractsRequest extends BasePagedQuery {
  search?: string | null;
  status?: ContractStatus | null;
  floor?: number | null;
}

/**
 * Response item for GET /Contracts
 * Corresponds to: ListContractsQueryDto.cs
 * Dates come as 'yyyy-MM-dd' (DateOnly on the backend).
 * endDate is set only for an ended contract (actual move-out date).
 */
export interface ListContractsQueryDto {
  id: number;
  studentId: number;
  studentName: string;
  studentEmail: string;
  roomId: number;
  roomNumber: string;
  floor: number;
  startDate: string;
  plannedEndDate: string;
  endDate?: string | null;
  status: ContractStatus;
}

/**
 * Paged response for GET /Contracts
 */
export type ListContractsResponse = PageResult<ListContractsQueryDto>;

/**
 * Response item for GET /Contracts/free-rooms
 * Corresponds to: GetFreeRoomsQueryDto.cs
 */
export interface FreeRoomDto {
  id: number;
  roomNumber: string;
  floor: number;
  capacity: number;
  hasPrivateBathroom: boolean;
  freeBeds: number;
}

/**
 * Response item for GET /Contracts/students-without-room
 * Corresponds to: GetStudentsWithoutRoomQueryDto.cs
 */
export interface StudentWithoutRoomDto {
  id: number;
  firstname: string;
  lastname: string;
  email: string;
}

// === COMMANDS (WRITE) ===

/**
 * Command for POST /Contracts
 * Corresponds to: MoveInCommand.cs
 */
export interface MoveInCommand {
  studentId: number;
  roomId: number;
  startDate: string;
  plannedEndDate: string;
  note?: string | null;
}

/**
 * Command for POST /Contracts/{id}/move-out
 * Corresponds to: MoveOutCommand.cs (the contract ID goes in the URL)
 */
export interface MoveOutCommand {
  endDate: string;
  note?: string | null;
}

/** Move-out business-rule codes (409) -> translation key of the message. */
export const MOVE_OUT_ERROR_KEYS: Record<string, string> = {
  'contracts.already_ended': 'CONTRACTS.ERRORS.ALREADY_ENDED',
  'contracts.end_before_start': 'CONTRACTS.ERRORS.END_BEFORE_START',
};
