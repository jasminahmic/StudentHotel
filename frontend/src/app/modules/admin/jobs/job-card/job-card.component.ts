import { Component, EventEmitter, Input, Output } from '@angular/core';
import {
  JOB_STATUS_KEYS,
  JobOverviewDto,
  JobRunStatus,
  JobScheduleKind,
  jobTranslationKey
} from '../../../../api-services/jobs/jobs-api.models';
import { jobDurationText, jobResultText } from '../job-run-text';

/**
 * One background job on the job status page: what it does, when it runs,
 * how its latest run ended, when it runs next, and a "Run now" button.
 */
@Component({
  selector: 'app-job-card',
  standalone: false,
  templateUrl: './job-card.component.html',
  styleUrl: './job-card.component.scss'
})
export class JobCardComponent {
  @Input({ required: true }) job!: JobOverviewDto;

  /** true while the page is starting this job (button shows a spinner). */
  @Input() starting = false;

  @Output() run = new EventEmitter<JobOverviewDto>();

  JobRunStatus = JobRunStatus;

  get nameKey(): string {
    return `JOBS.NAMES.${jobTranslationKey(this.job.key)}`;
  }

  get descriptionKey(): string {
    return `JOBS.DESCRIPTIONS.${jobTranslationKey(this.job.key)}`;
  }

  get scheduleKey(): string {
    return this.job.scheduleKind === JobScheduleKind.Monthly ? 'JOBS.SCHEDULE.MONTHLY' : 'JOBS.SCHEDULE.DAILY';
  }

  /** Running now, else the latest run's status; null = never ran. */
  get status(): JobRunStatus | null {
    if (this.job.isRunning) {
      return JobRunStatus.Running;
    }
    return this.job.lastRun?.status ?? null;
  }

  get statusKey(): string {
    return this.status ? JOB_STATUS_KEYS[this.status] : 'JOBS.STATUS.NEVER';
  }

  get result() {
    return this.job.lastRun ? jobResultText(this.job.lastRun) : null;
  }

  get duration(): string {
    return this.job.lastRun ? jobDurationText(this.job.lastRun) : '';
  }

  /** The next run is "now" when a run was missed: the scheduler starts it within a minute. */
  get nextRunIsNow(): boolean {
    return new Date(this.job.nextRunAtUtc).getTime() <= Date.now() + 60_000;
  }
}
