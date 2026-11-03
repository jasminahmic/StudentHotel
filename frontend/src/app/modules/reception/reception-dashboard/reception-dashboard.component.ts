import { Component, inject, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { DashboardApiService } from '../../../api-services/dashboard/dashboard-api.service';
import { ReceptionDashboardDto } from '../../../api-services/dashboard/dashboard-api.models';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';

/**
 * /reception – the reception start page: what needs attention today
 * (free beds, who is away, unpaid charges, planned move-outs) with links to the detail pages,
 * and the charts below (DashboardChartsComponent, story #16, reception only).
 * The numbers come from one request (GET /Dashboard/reception). Links are relative to /reception.
 */
@Component({
  selector: 'app-reception-dashboard',
  standalone: false,
  templateUrl: './reception-dashboard.component.html',
  styleUrl: './reception-dashboard.component.scss',
})
export class ReceptionDashboardComponent extends BaseComponent implements OnInit {
  private api = inject(DashboardApiService);
  private translate = inject(TranslateService);
  auth = inject(AuthFacadeService);

  data: ReceptionDashboardDto | null = null;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.startLoading();

    this.api.reception().subscribe({
      next: (data) => {
        this.data = data;
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('DASHBOARD.ERROR_LOAD'));
        console.error('Load dashboard error:', err);
      },
    });
  }

  /** Share of beds taken, 0-100 (for the bar). */
  get occupancyPercent(): number {
    if (!this.data?.totalBeds) return 0;
    return Math.round((this.data.occupiedBeds / this.data.totalBeds) * 100);
  }

  /** Share of this month's charges that are paid, 0-100 (for the bar). */
  get paidPercent(): number {
    const c = this.data?.charges;
    const all = (c?.paidCount ?? 0) + (c?.unpaidCount ?? 0);
    return all ? Math.round((c!.paidCount / all) * 100) : 0;
  }

  /** "October 2026" in the current language. */
  get period(): string {
    const c = this.data?.charges;
    return c ? `${this.translate.instant('CHARGES.MONTHS.' + c.month)} ${c.year}` : '';
  }

  /** The planned end date has passed but the student has not moved out yet. */
  isPastDate(date: string): boolean {
    return !!this.data && date < this.data.today; // both 'yyyy-MM-dd', so text order = date order
  }
}
