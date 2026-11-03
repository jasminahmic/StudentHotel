import {
  AfterViewInit,
  Component,
  ElementRef,
  Input,
  OnChanges,
  OnDestroy,
  ViewChild,
} from '@angular/core';
import {
  ArcElement,
  BarController,
  BarElement,
  CategoryScale,
  Chart,
  ChartData,
  ChartOptions,
  ChartType,
  DoughnutController,
  Filler,
  Legend,
  LinearScale,
  LineController,
  LineElement,
  PointElement,
  Tooltip,
} from 'chart.js';

// Chart.js only bundles what is registered here (bar, line and doughnut charts)
Chart.register(
  BarController,
  BarElement,
  LineController,
  LineElement,
  PointElement,
  DoughnutController,
  ArcElement,
  CategoryScale,
  LinearScale,
  Filler,
  Legend,
  Tooltip,
);

/**
 * Small wrapper around Chart.js (story #16): <app-chart type="bar" [data]="..." [options]="...">.
 * Chart.js draws on a <canvas>; this component creates the chart once the canvas exists,
 * redraws it when the inputs change (new data, other language) and destroys it on leave.
 * Declared in ReceptionModule (lazy), so Chart.js is not in the app's first download.
 */
@Component({
  selector: 'app-chart',
  standalone: false,
  template: '<div class="chart-box" [style.height.px]="height"><canvas #canvas></canvas></div>',
  styles: ['.chart-box { position: relative; width: 100%; }'],
})
export class ChartComponent implements AfterViewInit, OnChanges, OnDestroy {
  @Input({ required: true }) type!: ChartType;
  @Input({ required: true }) data!: ChartData;
  @Input() options: ChartOptions = {};
  @Input() height = 260;

  @ViewChild('canvas') private canvas!: ElementRef<HTMLCanvasElement>;
  private chart?: Chart;

  ngAfterViewInit(): void {
    this.draw();
  }

  ngOnChanges(): void {
    // The first change comes before the canvas exists; ngAfterViewInit draws then
    if (this.canvas) this.draw();
  }

  ngOnDestroy(): void {
    this.chart?.destroy();
  }

  private draw(): void {
    this.chart?.destroy();
    this.chart = new Chart(this.canvas.nativeElement, {
      type: this.type,
      data: this.data,
      options: { responsive: true, maintainAspectRatio: false, ...this.options },
    });
  }
}
