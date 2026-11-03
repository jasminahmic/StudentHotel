import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TranslateService } from '@ngx-translate/core';
import { ChartData, ChartOptions } from 'chart.js';
import { BaseComponent } from '../../../../core/components/base-classes/base-component';
import { DashboardApiService } from '../../../../api-services/dashboard/dashboard-api.service';
import { DashboardChartsDto } from '../../../../api-services/dashboard/dashboard-api.models';

// Same colours as the dashboard cards (reception-dashboard.component.scss)
const COLORS = {
  primary: '#4976b5',
  primaryLight: '#c5d5ec',
  paid: '#2e7d32',
  unpaid: '#e65100',
  cash: '#f0a030',
  grey: '#90a4ae',
};

/**
 * Charts under the dashboard numbers (story #16), drawn with Chart.js through <app-chart>:
 * charges per month (paid / unpaid), residents per month, payment methods, beds per floor.
 * Data: GET /Dashboard/charts?months=6|12. The charts are built again when the data
 * or the language changes, so labels are always translated.
 */
@Component({
  selector: 'app-dashboard-charts',
  standalone: false,
  templateUrl: './dashboard-charts.component.html',
  styleUrl: './dashboard-charts.component.scss',
})
export class DashboardChartsComponent extends BaseComponent implements OnInit {
  private api = inject(DashboardApiService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  readonly periodOptions = [6, 12];
  months = 6;
  data: DashboardChartsDto | null = null;

  chargesData?: ChartData<'bar'>;
  chargesOptions?: ChartOptions<'bar'>;
  residentsData?: ChartData<'line'>;
  residentsOptions?: ChartOptions<'line'>;
  methodsData?: ChartData<'doughnut'>;
  methodsOptions?: ChartOptions<'doughnut'>;
  floorsData?: ChartData<'bar'>;
  floorsOptions?: ChartOptions<'bar'>;

  ngOnInit(): void {
    this.load();

    this.translate.onLangChange
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.buildCharts());
  }

  load(): void {
    this.startLoading();

    this.api.charts(this.months).subscribe({
      next: (data) => {
        this.data = data;
        this.buildCharts();
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('DASHBOARD.CHARTS.ERROR_LOAD'));
        console.error('Load dashboard charts error:', err);
      },
    });
  }

  changePeriod(months: number): void {
    this.months = months;
    this.load();
  }

  /** true when there were no payments in the period (an empty doughnut is not drawn). */
  get noPayments(): boolean {
    const p = this.data?.paymentMethods;
    return !p || p.stripeCount + p.cashCount === 0;
  }

  private t(key: string, params?: object): string {
    return this.translate.instant(key, params);
  }

  /** "Okt 26" – short month name in the current language + short year. */
  private monthLabel(year: number, month: number): string {
    return `${this.t('CHARGES.MONTHS.' + month).slice(0, 3)} ${String(year).slice(2)}`;
  }

  private money(value: number): string {
    return `${value.toFixed(2)} ${this.t('CHARGES.CURRENCY')}`;
  }

  private buildCharts(): void {
    const d = this.data;
    if (!d) return;

    const labels = d.months.map((m) => this.monthLabel(m.year, m.month));
    const legend = { position: 'bottom' as const };

    // 1) Charges per month: paid and unpaid stacked = everything charged that month
    this.chargesData = {
      labels,
      datasets: [
        { label: this.t('DASHBOARD.CHARTS.PAID'), data: d.months.map((m) => m.paidAmount), backgroundColor: COLORS.paid },
        { label: this.t('DASHBOARD.CHARTS.UNPAID'), data: d.months.map((m) => m.unpaidAmount), backgroundColor: COLORS.unpaid },
      ],
    };
    this.chargesOptions = {
      plugins: {
        legend,
        tooltip: { callbacks: { label: (c) => `${c.dataset.label}: ${this.money(c.parsed.y ?? 0)}` } },
      },
      scales: {
        x: { stacked: true },
        y: { stacked: true, beginAtZero: true, title: { display: true, text: this.t('CHARGES.CURRENCY') } },
      },
    };

    // 2) Residents per month, with today's number of beds as a dashed line
    this.residentsData = {
      labels,
      datasets: [
        {
          label: this.t('DASHBOARD.CHARTS.RESIDENTS'),
          data: d.months.map((m) => m.residents),
          borderColor: COLORS.primary,
          backgroundColor: 'rgba(73, 118, 181, 0.15)',
          fill: true,
          tension: 0.3,
        },
        {
          label: this.t('DASHBOARD.CHARTS.BEDS_NOW'),
          data: d.months.map(() => d.totalBedsNow),
          borderColor: COLORS.grey,
          borderDash: [6, 4],
          pointRadius: 0,
        },
      ],
    };
    this.residentsOptions = {
      plugins: { legend },
      scales: { y: { beginAtZero: true, ticks: { precision: 0 } } },
    };

    // 3) Payment methods in the period: number of payments, the amount in the tooltip
    const p = d.paymentMethods;
    this.methodsData = {
      labels: [this.t('PAYMENTS.METHOD.STRIPE'), this.t('PAYMENTS.METHOD.CASH')],
      datasets: [{ data: [p.stripeCount, p.cashCount], backgroundColor: [COLORS.primary, COLORS.cash] }],
    };
    const amounts = [p.stripeAmount, p.cashAmount];
    this.methodsOptions = {
      plugins: {
        legend,
        tooltip: {
          callbacks: {
            label: (c) => ` ${this.t('DASHBOARD.CHARTS.PAYMENTS_COUNT', { count: c.parsed })} · ${this.money(amounts[c.dataIndex])}`,
          },
        },
      },
    };

    // 4) Beds per floor today: occupied + free stacked = all beds on the floor
    this.floorsData = {
      labels: d.floors.map((f) => this.t('DASHBOARD.CHARTS.FLOOR', { floor: f.floor })),
      datasets: [
        { label: this.t('DASHBOARD.CHARTS.OCCUPIED'), data: d.floors.map((f) => f.occupiedBeds), backgroundColor: COLORS.primary },
        { label: this.t('DASHBOARD.CHARTS.FREE'), data: d.floors.map((f) => f.totalBeds - f.occupiedBeds), backgroundColor: COLORS.primaryLight },
      ],
    };
    this.floorsOptions = {
      plugins: { legend },
      scales: {
        x: { stacked: true },
        y: { stacked: true, beginAtZero: true, ticks: { precision: 0 } },
      },
    };
  }
}
