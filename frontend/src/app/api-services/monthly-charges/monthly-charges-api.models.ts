import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

/**
 * Corresponds to: ChargeStatus.cs (same numbers - the API sends enums as numbers)
 */
export enum ChargeStatus {
  Unpaid = 1,
  Paid = 2,
}

/** Status -> translation key */
export const CHARGE_STATUS_KEYS: Record<ChargeStatus, string> = {
  [ChargeStatus.Unpaid]: 'CHARGES.STATUS.UNPAID',
  [ChargeStatus.Paid]: 'CHARGES.STATUS.PAID',
};

// === QUERIES (READ) ===

/**
 * Query parameters for GET /MonthlyCharges
 * Corresponds to: ListMonthlyChargesQuery.cs
 * A filter left null is not sent, so the backend does not apply it.
 */
export class ListMonthlyChargesRequest extends BasePagedQuery {
  search?: string | null;
  year?: number | null;
  month?: number | null;
  status?: ChargeStatus | null;
  /** true = only unpaid charges whose due date has passed */
  overdue?: boolean | null;
}

/**
 * Response item for GET /MonthlyCharges
 * Corresponds to: ListMonthlyChargesQueryDto.cs
 * dueDate comes as 'yyyy-MM-dd' (DateOnly on the backend).
 */
export interface ListMonthlyChargesQueryDto {
  id: number;
  contractId: number;
  studentName: string;
  studentEmail: string;
  roomNumber: string;
  year: number;
  month: number;
  amount: number;
  dueDate: string;
  status: ChargeStatus;
  paidAtUtc?: string | null;
  isOverdue: boolean;
}

/**
 * Paged response for GET /MonthlyCharges
 */
export type ListMonthlyChargesResponse = PageResult<ListMonthlyChargesQueryDto>;

/**
 * Query parameters for GET /MonthlyCharges/my
 * Corresponds to: ListMyChargesQuery.cs
 */
export class ListMyChargesRequest extends BasePagedQuery {
  status?: ChargeStatus | null;
}

/**
 * Response item for GET /MonthlyCharges/my
 * Corresponds to: ListMyChargesQueryDto.cs
 */
export interface ListMyChargesQueryDto {
  id: number;
  roomNumber: string;
  year: number;
  month: number;
  amount: number;
  dueDate: string;
  status: ChargeStatus;
  paidAtUtc?: string | null;
  isOverdue: boolean;
}

/**
 * Paged response for GET /MonthlyCharges/my
 */
export type ListMyChargesResponse = PageResult<ListMyChargesQueryDto>;

/**
 * Response for GET /MonthlyCharges/my/summary
 * Corresponds to: GetMyChargesSummaryQueryDto.cs
 */
export interface MyChargesSummaryDto {
  unpaidCount: number;
  unpaidTotal: number;
  overdueCount: number;
}

// === COMMANDS (WRITE) ===

/**
 * Command for POST /MonthlyCharges/generate
 * Corresponds to: GenerateMonthlyChargesCommand.cs
 */
export interface GenerateMonthlyChargesCommand {
  year: number;
  month: number;
}

/**
 * Response for POST /MonthlyCharges/generate
 * Corresponds to: GenerateMonthlyChargesResultDto.cs
 */
export interface GenerateMonthlyChargesResultDto {
  /** New charges created now */
  created: number;
  /** Contracts that already had a charge for this month */
  skipped: number;
}

/** Charges can be generated at most this many months ahead (MonthlyChargeEntity.Constraints). */
export const CHARGE_MAX_MONTHS_AHEAD = 1;

/** Years offered in the month pickers: next year (for December -> January), this year and the last two. */
export function chargeYearOptions(): number[] {
  const year = new Date().getFullYear();
  return [year + 1, year, year - 1, year - 2];
}
