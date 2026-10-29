import { Component, inject, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import {
  ChargeStatus,
  ListMyChargesQueryDto,
  ListMyChargesRequest,
  MyChargesSummaryDto
} from '../../../api-services/monthly-charges/monthly-charges-api.models';
import { MonthlyChargesApiService } from '../../../api-services/monthly-charges/monthly-charges-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';

/**
 * "My charges" (/student/charges): what the logged-in student owes, and every
 * monthly charge with its status. Paying online is added in story #11 (Stripe).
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
  private translate = inject(TranslateService);

  summary: MyChargesSummaryDto | null = null;

  displayedColumns: string[] = [
    'period',
    'roomNumber',
    'amount',
    'dueDate',
    'status'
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
    this.loadSummary();
    this.initList();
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
}
