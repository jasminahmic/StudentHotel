import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

/**
 * Corresponds to: BlacklistCategory.cs (same numbers - the API sends enums as numbers)
 */
export enum BlacklistCategory {
  UnpaidDebt = 1,
  Damage = 2,
  HouseRules = 3,
  Other = 4,
}

/** Category -> translation key */
export const BLACKLIST_CATEGORY_KEYS: Record<BlacklistCategory, string> = {
  [BlacklistCategory.UnpaidDebt]: 'BLACKLIST.CATEGORY.UNPAID_DEBT',
  [BlacklistCategory.Damage]: 'BLACKLIST.CATEGORY.DAMAGE',
  [BlacklistCategory.HouseRules]: 'BLACKLIST.CATEGORY.HOUSE_RULES',
  [BlacklistCategory.Other]: 'BLACKLIST.CATEGORY.OTHER',
};

export const BLACKLIST_CATEGORIES = [
  BlacklistCategory.UnpaidDebt,
  BlacklistCategory.Damage,
  BlacklistCategory.HouseRules,
  BlacklistCategory.Other,
];

/** Same limits as BlacklistEntryEntity.Constraints on the backend. */
export const BLACKLIST_CONSTRAINTS = {
  reasonMinLength: 5,
  reasonMaxLength: 500,
  liftNoteMaxLength: 300,
};

/** Backend business-rule codes (409) -> translation key of the message. */
export const BLACKLIST_ERROR_KEYS: Record<string, string> = {
  'blacklist.not_student': 'BLACKLIST.ERRORS.NOT_STUDENT',
  'blacklist.already_listed': 'BLACKLIST.ERRORS.ALREADY_LISTED',
  'blacklist.already_lifted': 'BLACKLIST.ERRORS.ALREADY_LIFTED',
};

// === QUERIES (READ) ===

/**
 * Query parameters for GET /Blacklist
 * Corresponds to: ListBlacklistEntriesQuery.cs
 */
export class ListBlacklistEntriesRequest extends BasePagedQuery {
  search?: string | null;
  category?: BlacklistCategory | null;
  /** true = active only, false = lifted only */
  isActive?: boolean | null;
  /** 'yyyy-MM-dd' */
  addedFrom?: string | null;
  /** 'yyyy-MM-dd' */
  addedTo?: string | null;
}

/**
 * Response item for GET /Blacklist
 * Corresponds to: ListBlacklistEntriesQueryDto.cs
 */
export interface ListBlacklistEntriesQueryDto {
  id: number;
  studentId: number;
  studentName: string;
  studentEmail: string;
  currentRoomNumber?: string | null;
  category: BlacklistCategory;
  reason: string;
  addedAtUtc: string;
  addedByName?: string | null;
  isActive: boolean;
  liftedAtUtc?: string | null;
  liftedByName?: string | null;
  liftNote?: string | null;
}

export type ListBlacklistEntriesResponse = PageResult<ListBlacklistEntriesQueryDto>;

/**
 * Response for GET /Blacklist/{id}
 * Corresponds to: GetBlacklistEntryByIdQueryDto.cs
 */
export interface GetBlacklistEntryByIdQueryDto {
  id: number;
  studentId: number;
  studentName: string;
  studentEmail: string;
  category: BlacklistCategory;
  reason: string;
  addedAtUtc: string;
  isActive: boolean;
}

/**
 * Response item for GET /Blacklist/candidates
 * Corresponds to: GetBlacklistCandidatesQueryDto.cs
 */
export interface BlacklistCandidateDto {
  id: number;
  firstname: string;
  lastname: string;
  email: string;
}

// === COMMANDS (WRITE) ===

/**
 * Body for POST /Blacklist
 * Corresponds to: CreateBlacklistEntryCommand.cs
 */
export interface CreateBlacklistEntryCommand {
  studentId: number;
  category: BlacklistCategory;
  reason: string;
}

/**
 * Body for PUT /Blacklist/{id}
 * Corresponds to: UpdateBlacklistEntryCommand.cs
 */
export interface UpdateBlacklistEntryCommand {
  category: BlacklistCategory;
  reason: string;
}

/**
 * Body for POST /Blacklist/{id}/lift
 * Corresponds to: LiftBlacklistEntryCommand.cs
 */
export interface LiftBlacklistEntryCommand {
  note?: string | null;
}
