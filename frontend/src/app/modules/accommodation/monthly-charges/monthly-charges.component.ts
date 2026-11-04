import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatDialog } from '@angular/material/dialog';
import { ActivatedRoute } from '@angular/router';
import { Subject, debounceTime } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import {
  ChargeStatus,
  chargeYearOptions,
  GenerateMonthlyChargesCommand,
  ListMonthlyChargesQueryDto,
  ListMonthlyChargesRequest
} from '../../../api-services/monthly-charges/monthly-charges-api.models';
import { MonthlyChargesApiService } from '../../../api-services/monthly-charges/monthly-charges-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { GenerateChargesDialogComponent } from './generate-charges-dialog/generate-charges-dialog.component';
import { MarkPaidDialogComponent } from './mark-paid-dialog/mark-paid-dialog.component';
import { NetworkStatusService } from '../../../core/services/offline/network-status.service';
import { OfflineQueueService } from '../../../core/services/offline/offline-queue.service';

/** One "Status" select in the UI; "overdue" is sent to the API as overdue=true. */
export type ChargeStatusFilter = 'unpaid' | 'paid' | 'overdue' | null;

/**
 * Monthly charges list. The same page is used in the admin and the reception area
 * (/admin/charges and /reception/charges); both can generate the charges for a month.
 * Only reception (route data { canMarkPaid: true }) can mark a charge as paid in cash.
 * ?status=unpaid opens the list filtered (link from the payments page).
 */
@Component({
  selector: 'app-monthly-charges',
  standalone: false,
  templateUrl: './monthly-charges.component.html',
  styleUrl: './monthly-charges.component.scss'
})
export class MonthlyChargesComponent
  extends BaseListPagedComponent<ListMonthlyChargesQueryDto, ListMonthlyChargesRequest>
  implements OnInit {

  private api = inject(MonthlyChargesApiService);
  private translate = inject(TranslateService);
  private dialog = inject(MatDialog);
  private destroyRef = inject(DestroyRef);
  private route = inject(ActivatedRoute);

  /** Story #18 (PWA): online state and changes waiting to sync. */
  network = inject(NetworkStatusService);
  offlineQueue = inject(OfflineQueueService);

  /** Reception: "Mark as paid" for exceptional cash payments. */
  canMarkPaid = this.route.snapshot.data['canMarkPaid'] === true;

  typedFilterChange$ = new Subject<void>();

  displayedColumns: string[] = [
    'student',
    'roomNumber',
    'period',
    'amount',
    'dueDate',
    'status'
  ];

  months = Array.from({ length: 12 }, (_, i) => i + 1);
  years = chargeYearOptions();
  statusFilter: ChargeStatusFilter = null;

  constructor() {
    super();
    this.request = new ListMonthlyChargesRequest();
    this.request.paging.pageSize = 10;
    // Reception mostly checks the current month
    const today = new Date();
    this.request.year = today.getFullYear();
    this.request.month = today.getMonth() + 1;
    this.request.sortBy = 'student';
    this.request.sortDescending = false;

    if (this.canMarkPaid) {
      this.displayedColumns.push('actions');
    }

    const status = this.route.snapshot.queryParamMap.get('status');
    if (status === 'unpaid' || status === 'paid' || status === 'overdue') {
      this.statusFilter = status;
      this.applyStatusFilter();
    }
  }

  ngOnInit(): void {
    // The search field reloads 400 ms after the user stops typing
    this.typedFilterChange$
      .pipe(debounceTime(400), takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.onFilterChange());

    // Story #18: reload after offline changes were sent to the server
    this.offlineQueue.synced$
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.loadPagedData());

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
        this.stopLoading(this.translate.instant('CHARGES.ERROR_LOAD'));
        console.error('Load monthly charges error:', err);
      }
    });
  }

  // === Filters ===

  get hasFilters(): boolean {
    const r = this.request;
    return !!r.search || r.year != null || r.month != null || this.statusFilter != null;
  }

  /** Any filter changed -> start again from page 1. */
  onFilterChange(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onStatusFilterChange(): void {
    this.applyStatusFilter();
    this.onFilterChange();
  }

  private applyStatusFilter(): void {
    this.request.status =
      this.statusFilter === 'paid' ? ChargeStatus.Paid :
      this.statusFilter === 'unpaid' ? ChargeStatus.Unpaid : null;
    this.request.overdue = this.statusFilter === 'overdue' ? true : null;
  }

  onClearFilters(): void {
    this.request.search = null;
    this.request.year = null;
    this.request.month = null;
    this.statusFilter = null;
    this.request.status = null;
    this.request.overdue = null;
    this.onFilterChange();
  }

  /** Paid / overdue / unpaid -> CSS class and translation key of the status chip. */
  statusOf(c: ListMonthlyChargesQueryDto): 'paid' | 'overdue' | 'unpaid' {
    if (c.status === ChargeStatus.Paid) return 'paid';
    return c.isOverdue ? 'overdue' : 'unpaid';
  }

  // === UI Actions ===

  /** Reception: exceptional cash payment, confirmed in a dialog. */
  onMarkPaid(c: ListMonthlyChargesQueryDto): void {
    this.dialog
      .open(MarkPaidDialogComponent, { data: c, width: '480px', maxWidth: '95vw' })
      .afterClosed()
      .subscribe((changed?: boolean) => {
        if (changed) {
          this.loadPagedData();
        }
      });
  }

  onGenerate(): void {
    // Suggest the month that is shown, or the current month
    const today = new Date();
    const data: GenerateMonthlyChargesCommand = {
      year: this.request.year ?? today.getFullYear(),
      month: this.request.month ?? today.getMonth() + 1
    };

    this.dialog
      .open(GenerateChargesDialogComponent, { data, width: '440px', maxWidth: '95vw' })
      .afterClosed()
      .subscribe((generated?: GenerateMonthlyChargesCommand) => {
        if (generated) {
          // Show the month that was just generated
          this.request.year = generated.year;
          this.request.month = generated.month;
          this.onFilterChange();
        }
      });
  }
}
