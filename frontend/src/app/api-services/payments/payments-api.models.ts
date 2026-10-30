import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

/**
 * Corresponds to: PaymentMethod.cs (same numbers - the API sends enums as numbers)
 */
export enum PaymentMethod {
  Stripe = 1,
  Cash = 2,
}

/** Method -> translation key */
export const PAYMENT_METHOD_KEYS: Record<PaymentMethod, string> = {
  [PaymentMethod.Stripe]: 'PAYMENTS.METHOD.STRIPE',
  [PaymentMethod.Cash]: 'PAYMENTS.METHOD.CASH',
};

/** PaymentEntity.Constraints */
export const PAYMENT_NOTE_MAX_LENGTH = 300;

/** Backend business-rule codes (409) -> translation key of the message. */
export const PAYMENT_ERROR_KEYS: Record<string, string> = {
  'payments.not_configured': 'PAYMENTS.ERRORS.NOT_CONFIGURED',
  'payments.already_paid': 'PAYMENTS.ERRORS.ALREADY_PAID',
  'payments.stripe_error': 'PAYMENTS.ERRORS.STRIPE_ERROR',
  'payments.amount_mismatch': 'PAYMENTS.ERRORS.AMOUNT_MISMATCH',
};

// === QUERIES (READ) ===

/**
 * Query parameters for GET /Payments
 * Corresponds to: ListPaymentsQuery.cs
 * dateFrom / dateTo are 'yyyy-MM-dd' (DateOnly on the backend).
 */
export class ListPaymentsRequest extends BasePagedQuery {
  search?: string | null;
  method?: PaymentMethod | null;
  dateFrom?: string | null;
  dateTo?: string | null;
}

/**
 * Response item for GET /Payments
 * Corresponds to: ListPaymentsQueryDto.cs
 */
export interface ListPaymentsQueryDto {
  id: number;
  monthlyChargeId: number;
  studentName: string;
  studentEmail: string;
  roomNumber: string;
  year: number;
  month: number;
  amount: number;
  method: PaymentMethod;
  paidAtUtc: string;
  stripePaymentIntentId?: string | null;
  recordedByName?: string | null;
  note?: string | null;
}

export type ListPaymentsResponse = PageResult<ListPaymentsQueryDto>;

/**
 * Response for GET /Payments/summary (current month)
 * Corresponds to: GetPaymentsSummaryQueryDto.cs
 */
export interface PaymentsSummaryDto {
  year: number;
  month: number;
  paidCount: number;
  paidTotal: number;
  unpaidCount: number;
  unpaidTotal: number;
  overdueCount: number;
}

// === COMMANDS (WRITE) ===

/**
 * Response for POST /Payments/checkout
 * Corresponds to: StartStripeCheckoutResultDto.cs
 */
export interface StartStripeCheckoutResultDto {
  /** Stripe's payment page; the browser goes there. */
  checkoutUrl: string;
}

/**
 * Response for POST /Payments/confirm
 * Corresponds to: ConfirmStripePaymentResultDto.cs
 */
export interface ConfirmStripePaymentResultDto {
  monthlyChargeId: number;
  year: number;
  month: number;
  amount: number;
  /** false = the student left Stripe's page without paying */
  isPaid: boolean;
}

/**
 * Body for POST /Payments/charges/{id}/mark-paid
 * Corresponds to: MarkChargeAsPaidCommand.cs
 */
export interface MarkChargeAsPaidCommand {
  note?: string | null;
}
