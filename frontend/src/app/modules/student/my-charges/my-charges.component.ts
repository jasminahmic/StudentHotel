import { Component, inject, OnInit } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import {
  ChargeStatus,
  ListMyChargesQueryDto,
  ListMyChargesRequest,
  MyChargesSummaryDto
} from '../../../api-services/monthly-charges/monthly-charges-api.models';
import { MonthlyChargesApiService } from '../../../api-services/monthly-charges/monthly-charges-api.service';
import { PAYMENT_ERROR_KEYS } from '../../../api-services/payments/payments-api.models';
import { PaymentsApiService } from '../../../api-services/payments/payments-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { ToasterService } from '../../../core/services/toaster.service';

/**
 * "My charges" (/student/charges): what the logged-in student owes, and every
 * monthly charge with its status. An unpaid charge is paid online with Stripe (#11):
 * "Pay" opens Stripe's payment page, and Stripe sends the student back here with
 * ?payment=success&session_id=... (or ?payment=cancelled); the backend then checks
 * the payment with Stripe and saves it.
 */
@Component({
  selector: 'app-my-charges',
  standalone: false,
  templateUrl: './my-charges.component.html',
  styleUrl: './my-charges.component.scss'
})
export class MyChargesComponent
  extends BaseListPagedComponent<ListMyChargesQueryDto, ListMyChargesRequest>
  implements OnInit {

  private api = inject(MonthlyChargesApiService);
  private paymentsApi = inject(PaymentsApiService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  summary: MyChargesSummaryDto | null = null;

  /** Charge whose payment page is being opened (its button shows "Redirecting..."). */
  payingId: number | null = null;

  /** true while the backend checks a payment with Stripe after the student came back. */
  isConfirming = false;

  displayedColumns: string[] = [
    'period',
    'roomNumber',
    'amount',
    'dueDate',
    'status',
    'actions'
  ];

  constructor() {
    super();
    this.request = new ListMyChargesRequest();
    this.request.paging.pageSize = 10;
    // Newest month first
    this.request.sortBy = 'period';
    this.request.sortDescending = true;
  }

  ngOnInit(): void {
    const params = this.route.snapshot.queryParamMap;
    const outcome = params.get('payment');
    const sessionId = params.get('session_id');

    if (outcome) {
      // Remove the Stripe parameters, so a page refresh does not show the message again
      this.router.navigate([], { relativeTo: this.route, queryParams: {}, replaceUrl: true });
    }

    if (outcome === 'success' && sessionId) {
      this.confirmPayment(sessionId);
      return;
    }

    if (outcome === 'cancelled') {
      this.notify('info', 'PAYMENTS.MY.CANCELLED');
    }

    this.reload();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.my(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('CHARGES.ERROR_LOAD'));
        console.error('Load my charges error:', err);
      }
    });
  }

  private reload(): void {
    this.loadSummary();
    this.initList();
  }

  private loadSummary(): void {
    this.api.mySummary().subscribe({
      next: (summary) => this.summary = summary,
      // The table shows the error; the summary card just stays hidden
      error: (err) => console.error('Load my charges summary error:', err)
    });
  }

  /** Paid / overdue / unpaid -> CSS class and translation key of the status chip. */
  statusOf(c: ListMyChargesQueryDto): 'paid' | 'overdue' | 'unpaid' {
    if (c.status === ChargeStatus.Paid) return 'paid';
    return c.isOverdue ? 'overdue' : 'unpaid';
  }

  canPay(c: ListMyChargesQueryDto): boolean {
    return c.status === ChargeStatus.Unpaid;
  }

  // === Stripe ===

  onPay(c: ListMyChargesQueryDto): void {
    if (this.payingId !== null) return;

    this.payingId = c.id;

    this.paymentsApi.startCheckout(c.id).subscribe({
      // Leaves the app: the student pays on Stripe's page and Stripe sends them back here
      next: (result) => window.location.href = result.checkoutUrl,
      error: (err: HttpErrorResponse) => {
        this.payingId = null;
        this.notify('error', this.errorKey(err, 'PAYMENTS.MY.ERROR_START'));
        if (err.error?.code === 'payments.already_paid') this.reload();
        console.error('Start Stripe checkout error:', err);
      }
    });
  }

  private confirmPayment(sessionId: string): void {
    this.isConfirming = true;

    this.paymentsApi.confirm(sessionId).subscribe({
      next: (result) => {
        this.isConfirming = false;
        if (result.isPaid) {
          this.notify('success', 'PAYMENTS.MY.SUCCESS', {
            amount: result.amount.toFixed(2),
            month: result.month,
            year: result.year
          });
        } else {
          this.notify('info', 'PAYMENTS.MY.NOT_PAID');
        }
        this.reload();
      },
      error: (err: HttpErrorResponse) => {
        this.isConfirming = false;
        this.notify('error', this.errorKey(err, 'PAYMENTS.MY.ERROR_CONFIRM'));
        this.reload();
        console.error('Confirm Stripe payment error:', err);
      }
    });
  }

  /** 409 with a known code -> its message; anything else -> the fallback message. */
  private errorKey(err: HttpErrorResponse, fallbackKey: string): string {
    const code: string | undefined = err.error?.code;
    return (err.status === 409 && code && PAYMENT_ERROR_KEYS[code]) || fallbackKey;
  }

  /**
   * translate.get (not instant): after coming back from Stripe the whole app starts again,
   * and the translations may not be loaded yet at this point.
   */
  private notify(kind: 'success' | 'info' | 'error', key: string, params?: object): void {
    this.translate.get(key, params).subscribe((message: string) => {
      if (kind === 'success') this.toaster.success(message, 6000);
      else if (kind === 'info') this.toaster.info(message, 6000);
      else this.toaster.error(message, 6000);
    });
  }
}
