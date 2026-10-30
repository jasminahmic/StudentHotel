import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { Subject, debounceTime } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import {
  ListPaymentsQueryDto,
  ListPaymentsRequest,
  PAYMENT_METHOD_KEYS,
  PaymentMethod,
  PaymentsSummaryDto
} from '../../../api-services/payments/payments-api.models';
import { PaymentsApiService } from '../../../api-services/payments/payments-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { MoveInFormService } from '../contracts/services/move-in-form.service';

/**
 * Payments (/admin/payments and /reception/payments): read-only list of every payment
 * (Stripe and reception's cash payments) with filters and paging, and at the top the
 * paid / unpaid charges of the current month. Cash is recorded on the charges page.
 */
@Component({
  selector: 'app-payments',
  standalone: false,
  templateUrl: './payments.component.html',
  styleUrl: './payments.component.scss'
})
export class PaymentsComponent
  extends BaseListPagedComponent<ListPaymentsQueryDto, ListPaymentsRequest>
  implements OnInit {

  private api = inject(PaymentsApiService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  typedFilterChange$ = new Subject<void>();

  summary: PaymentsSummaryDto | null = null;

  displayedColumns: string[] = [
    'paidAt',
    'student',
    'roomNumber',
    'period',
    'amount',
    'method'
  ];

  methods = [PaymentMethod.Stripe, PaymentMethod.Cash];
  methodKeys = PAYMENT_METHOD_KEYS;
  PaymentMethod = PaymentMethod;

  // Date pickers work with Date; the request gets 'yyyy-MM-dd'
  dateFrom: Date | null = null;
  dateTo: Date | null = null;
  today = MoveInFormService.today();

  constructor() {
    super();
    this.request = new ListPaymentsRequest();
    this.request.paging.pageSize = 10;
    // Newest payment first
    this.request.sortBy = 'paidAt';
    this.request.sortDescending = true;
  }

  ngOnInit(): void {
    // The search field reloads 400 ms after the user stops typing
    this.typedFilterChange$
      .pipe(debounceTime(400), takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.onFilterChange());

    this.loadSummary();
    this.initList();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('PAYMENTS.ERROR_LOAD'));
        console.error('Load payments error:', err);
      }
    });
  }

  private loadSummary(): void {
    this.api.summary().subscribe({
      next: (summary) => this.summary = summary,
      // The table shows the error; the summary tiles just stay hidden
      error: (err) => console.error('Load payments summary error:', err)
    });
  }

  methodKey(p: ListPaymentsQueryDto): string {
    return PAYMENT_METHOD_KEYS[p.method];
  }

  // === Filters ===

  get hasFilters(): boolean {
    const r = this.request;
    return !!r.search || r.method != null || this.dateFrom != null || this.dateTo != null;
  }

  /** Any filter changed -> start again from page 1. */
  onFilterChange(): void {
    this.paging.page = 1;
    this.loadPagedData();
  }

  onDateChange(): void {
    this.request.dateFrom = this.dateFrom ? MoveInFormService.toDateOnly(this.dateFrom) : null;
    this.request.dateTo = this.dateTo ? MoveInFormService.toDateOnly(this.dateTo) : null;
    this.onFilterChange();
  }

  /** Monthly charges page of the same area, showing this month's unpaid charges. */
  onShowUnpaid(): void {
    this.router.navigate(['../charges'], { relativeTo: this.route, queryParams: { status: 'unpaid' } });
  }

  onClearFilters(): void {
    this.request.search = null;
    this.request.method = null;
    this.dateFrom = null;
    this.dateTo = null;
    this.request.dateFrom = null;
    this.request.dateTo = null;
    this.onFilterChange();
  }
}
