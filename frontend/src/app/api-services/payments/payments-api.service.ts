import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ConfirmStripePaymentResultDto,
  ListPaymentsRequest,
  ListPaymentsResponse,
  MarkChargeAsPaidCommand,
  PaymentsSummaryDto,
  StartStripeCheckoutResultDto
} from './payments-api.models';
import { buildHttpParams } from '../../core/models/build-http-params';

@Injectable({
  providedIn: 'root'
})
export class PaymentsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Payments`;
  private http = inject(HttpClient);

  /**
   * POST /Payments/checkout
   * Student: returns Stripe's payment page for one of their own unpaid charges.
   */
  startCheckout(monthlyChargeId: number): Observable<StartStripeCheckoutResultDto> {
    return this.http.post<StartStripeCheckoutResultDto>(`${this.baseUrl}/checkout`, { monthlyChargeId });
  }

  /**
   * POST /Payments/confirm
   * Student is back from Stripe: the backend checks the session with Stripe and saves the payment.
   */
  confirm(sessionId: string): Observable<ConfirmStripePaymentResultDto> {
    return this.http.post<ConfirmStripePaymentResultDto>(`${this.baseUrl}/confirm`, { sessionId });
  }

  /**
   * POST /Payments/charges/{id}/mark-paid
   * Reception: records an exceptional cash payment.
   */
  markAsPaid(chargeId: number, payload: MarkChargeAsPaidCommand): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/charges/${chargeId}/mark-paid`, payload);
  }

  /**
   * GET /Payments
   * Paged, read-only list of payments with optional filters (reception and admin).
   */
  list(request?: ListPaymentsRequest): Observable<ListPaymentsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListPaymentsResponse>(this.baseUrl, {
      params,
    });
  }

  /**
   * GET /Payments/summary
   * Paid and unpaid charges of the current month.
   */
  summary(): Observable<PaymentsSummaryDto> {
    return this.http.get<PaymentsSummaryDto>(`${this.baseUrl}/summary`);
  }
}
