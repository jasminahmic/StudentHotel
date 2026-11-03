import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Subscription, timer } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import {
  JOB_ERROR_KEYS,
  JOB_KEYS,
  JOB_STATUS_KEYS,
  JOB_TRIGGER_KEYS,
  JobOverviewDto,
  JobRunDto,
  JobRunStatus,
  JobTrigger,
  jobTranslationKey,
  ListJobRunsRequest
} from '../../../api-services/jobs/jobs-api.models';
import { JobsApiService } from '../../../api-services/jobs/jobs-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { ToasterService } from '../../../core/services/toaster.service';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { MoveInFormService } from '../../accommodation/contracts/services/move-in-form.service';
import { jobDurationText, jobResultText } from './job-run-text';

/** While a job is running, the page reloads itself this often. */
const REFRESH_WHILE_RUNNING_MS = 3000;

/**
 * Job status page (/admin/jobs, story #15): a card per background job (state, last and next run,
 * "Run now") and below it the paged history of all runs with filters and sort by column.
 * While a job is running the page refreshes every 3 seconds, so the admin sees it finish.
 */
@Component({
  selector: 'app-jobs',
  standalone: false,
  templateUrl: './jobs.component.html',
  styleUrl: './jobs.component.scss'
})
export class JobsComponent
  extends BaseListPagedComponent<JobRunDto, ListJobRunsRequest>
  implements OnInit {

  private api = inject(JobsApiService);
  private translate = inject(TranslateService);
  private toaster = inject(ToasterService);
  private dialogHelper = inject(DialogHelperService);
  private destroyRef = inject(DestroyRef);

  jobs: JobOverviewDto[] = [];
  jobsError: string | null = null;

  /** Job whose "Run now" request is on its way. */
  startingKey: string | null = null;

  private refreshTimer?: Subscription;

  displayedColumns: string[] = ['startedAt', 'job', 'trigger', 'status', 'processed', 'duration'];

  jobKeys = JOB_KEYS;
  statuses = [JobRunStatus.Running, JobRunStatus.Succeeded, JobRunStatus.Failed];
  triggers = [JobTrigger.Schedule, JobTrigger.Manual];
  statusKeys = JOB_STATUS_KEYS;
  triggerKeys = JOB_TRIGGER_KEYS;
  JobRunStatus = JobRunStatus;

  // Date pickers work with Date; the request gets 'yyyy-MM-dd'
  dateFrom: Date | null = null;
  dateTo: Date | null = null;
  today = MoveInFormService.today();

  constructor() {
    super();
    this.request = new ListJobRunsRequest();
    this.request.paging.pageSize = 10;
    // Newest run first
    this.request.sortBy = 'startedAt';
    this.request.sortDescending = true;

    this.destroyRef.onDestroy(() => this.refreshTimer?.unsubscribe());
  }

  ngOnInit(): void {
    this.loadJobs();
    this.initList();
  }

  // === Loading ===

  private loadJobs(): void {
    this.api.overview().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (jobs) => {
        this.jobs = jobs;
        this.jobsError = null;
        this.scheduleRefresh();
      },
      error: (err) => {
        this.jobsError = this.translate.instant('JOBS.ERROR_LOAD');
        console.error('Load jobs error:', err);
      }
    });
  }

  protected loadPagedData(silent = false): void {
    if (!silent) {
      this.startLoading();
    }

    this.api.runs(this.request).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('JOBS.ERROR_LOAD'));
        console.error('Load job runs error:', err);
      }
    });
  }

  /** Something is running -> reload the cards and the table in a few seconds (quietly, no loading bar). */
  private scheduleRefresh(): void {
    this.refreshTimer?.unsubscribe();

    if (!this.jobs.some(j => j.isRunning)) {
      return;
    }

    this.refreshTimer = timer(REFRESH_WHILE_RUNNING_MS).subscribe(() => {
      this.loadJobs();
      this.loadPagedData(true);
    });
  }

  onRefresh(): void {
    this.loadJobs();
    this.loadPagedData();
  }

  // === Run now ===

  onRunNow(job: JobOverviewDto): void {
    const name = this.translate.instant(this.jobNameKey(job.key));

    this.dialogHelper.confirm('JOBS.DIALOGS.RUN_TITLE', 'JOBS.DIALOGS.RUN_MESSAGE', { name }, 'play_circle')
      .subscribe(result => {
        if (result?.button !== DialogButton.YES) {
          return;
        }

        this.startingKey = job.key;
        this.api.run(job.key).subscribe({
          next: () => {
            this.startingKey = null;
            this.toaster.success(this.translate.instant('JOBS.DIALOGS.RUN_STARTED', { name }));
            this.onRefresh();
          },
          error: (err: HttpErrorResponse) => {
            this.startingKey = null;
            const ruleKey = err.status === 409 && err.error?.code ? JOB_ERROR_KEYS[err.error.code] : undefined;
            this.toaster.error(this.translate.instant(ruleKey ?? 'JOBS.ERRORS.START_FAILED'));
            console.error('Run job error:', err);
            this.onRefresh();
          }
        });
      });
  }

  // === Table texts ===

  jobNameKey(jobKey: string): string {
    return `JOBS.NAMES.${jobTranslationKey(jobKey)}`;
  }

  statusKey(run: JobRunDto): string {
    return JOB_STATUS_KEYS[run.status];
  }

  triggerKey(run: JobRunDto): string {
    return JOB_TRIGGER_KEYS[run.trigger];
  }

  result(run: JobRunDto) {
    return jobResultText(run);
  }

  duration(run: JobRunDto): string {
    return jobDurationText(run);
  }

  // === Filters ===

  get hasFilters(): boolean {
    const r = this.request;
    return !!r.jobKey || r.status != null || r.trigger != null || this.dateFrom != null || this.dateTo != null;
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

  onClearFilters(): void {
    this.request.jobKey = null;
    this.request.status = null;
    this.request.trigger = null;
    this.dateFrom = null;
    this.dateTo = null;
    this.request.dateFrom = null;
    this.request.dateTo = null;
    this.onFilterChange();
  }
}
