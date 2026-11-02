import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

/**
 * Corresponds to: AbsenceStatus.cs (same numbers - the API sends enums as numbers)
 */
export enum AbsenceStatus {
  Upcoming = 1,
  Away = 2,
  Finished = 3,
}

/** Status -> translation key */
export const ABSENCE_STATUS_KEYS: Record<AbsenceStatus, string> = {
  [AbsenceStatus.Upcoming]: 'ABSENCES.STATUS.UPCOMING',
  [AbsenceStatus.Away]: 'ABSENCES.STATUS.AWAY',
  [AbsenceStatus.Finished]: 'ABSENCES.STATUS.FINISHED',
};

/** Same limits as AbsenceNoticeEntity.Constraints on the backend. */
export const ABSENCE_CONSTRAINTS = {
  leaveDateMaxDaysInFuture: 180,
  maxDurationDays: 90,
  noteMaxLength: 300,
};

/** Backend business-rule codes (409) -> translation key of the message. */
export const ABSENCE_ERROR_KEYS: Record<string, string> = {
  'absences.no_contract': 'ABSENCES.ERRORS.NO_CONTRACT',
  'absences.before_move_in': 'ABSENCES.ERRORS.BEFORE_MOVE_IN',
  'absences.overlap': 'ABSENCES.ERRORS.OVERLAP',
  'absences.already_finished': 'ABSENCES.ERRORS.ALREADY_FINISHED',
};

// === QUERIES (READ) ===

/**
 * Query parameters for GET /AbsenceNotices
 * Corresponds to: ListAbsenceNoticesQuery.cs
 */
export class ListAbsenceNoticesRequest extends BasePagedQuery {
  search?: string | null;
  status?: AbsenceStatus | null;
  floor?: number | null;
}

/**
 * Response item for GET /AbsenceNotices
 * Corresponds to: ListAbsenceNoticesQueryDto.cs
 */
export interface ListAbsenceNoticesQueryDto {
  id: number;
  studentName: string;
  studentEmail: string;
  roomNumber: string;
  floor: number;
  leaveDate: string;
  returnDate: string;
  note?: string | null;
  status: AbsenceStatus;
}

export type ListAbsenceNoticesResponse = PageResult<ListAbsenceNoticesQueryDto>;

/**
 * Query parameters for GET /AbsenceNotices/my
 * Corresponds to: ListMyAbsenceNoticesQuery.cs
 */
export class ListMyAbsenceNoticesRequest extends BasePagedQuery {
}

/**
 * Response item for GET /AbsenceNotices/my
 * Corresponds to: ListMyAbsenceNoticesQueryDto.cs
 */
export interface ListMyAbsenceNoticesQueryDto {
  id: number;
  roomNumber: string;
  leaveDate: string;
  returnDate: string;
  note?: string | null;
  status: AbsenceStatus;
}

export type ListMyAbsenceNoticesResponse = PageResult<ListMyAbsenceNoticesQueryDto>;

// === COMMANDS (WRITE) ===

/**
 * Body for POST /AbsenceNotices
 * Corresponds to: CreateAbsenceNoticeCommand.cs
 * Dates are 'yyyy-MM-dd' (DateOnly on the backend).
 */
export interface CreateAbsenceNoticeCommand {
  leaveDate: string;
  returnDate: string;
  note?: string | null;
}
