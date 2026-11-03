import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

/**
 * Corresponds to: JobRunStatus.cs (same numbers - the API sends enums as numbers)
 */
export enum JobRunStatus {
  Running = 1,
  Succeeded = 2,
  Failed = 3,
}

/**
 * Corresponds to: JobTrigger.cs
 */
export enum JobTrigger {
  Schedule = 1,
  Manual = 2,
}

/**
 * Corresponds to: JobScheduleKind (JobSchedule.cs)
 */
export enum JobScheduleKind {
  Daily = 1,
  Monthly = 2,
}

/** Corresponds to: JobKeys (IBackgroundJob.cs) */
export const JOB_KEYS = ['monthly-charges', 'payment-reminders'] as const;

/** 'monthly-charges' -> 'MONTHLY_CHARGES' (translation keys under JOBS.NAMES, JOBS.DESCRIPTIONS, JOBS.RESULT) */
export function jobTranslationKey(jobKey: string): string {
  return jobKey.toUpperCase().replace(/-/g, '_');
}

export const JOB_STATUS_KEYS: Record<JobRunStatus, string> = {
  [JobRunStatus.Running]: 'JOBS.STATUS.RUNNING',
  [JobRunStatus.Succeeded]: 'JOBS.STATUS.SUCCEEDED',
  [JobRunStatus.Failed]: 'JOBS.STATUS.FAILED',
};

export const JOB_TRIGGER_KEYS: Record<JobTrigger, string> = {
  [JobTrigger.Schedule]: 'JOBS.TRIGGER.SCHEDULE',
  [JobTrigger.Manual]: 'JOBS.TRIGGER.MANUAL',
};

/** Backend business-rule codes (409) -> translation key of the message. */
export const JOB_ERROR_KEYS: Record<string, string> = {
  'jobs.already_running': 'JOBS.ERRORS.ALREADY_RUNNING',
};

// === QUERIES (READ) ===

/**
 * Response item for GET /Jobs/runs (also the "last run" in GET /Jobs)
 * Corresponds to: ListJobRunsQueryDto.cs
 */
export interface JobRunDto {
  id: number;
  jobKey: string;
  trigger: JobTrigger;
  startedByName?: string | null;
  startedAtUtc: string;
  finishedAtUtc?: string | null;
  status: JobRunStatus;
  itemsProcessed: number;
  itemsSkipped: number;
  itemsFailed: number;
  error?: string | null;
}

/**
 * Query parameters for GET /Jobs/runs
 * Corresponds to: ListJobRunsQuery.cs
 * dateFrom / dateTo are 'yyyy-MM-dd' (DateOnly on the backend).
 */
export class ListJobRunsRequest extends BasePagedQuery {
  jobKey?: string | null;
  status?: JobRunStatus | null;
  trigger?: JobTrigger | null;
  dateFrom?: string | null;
  dateTo?: string | null;
}

export type ListJobRunsResponse = PageResult<JobRunDto>;

/**
 * Response item for GET /Jobs
 * Corresponds to: GetJobsOverviewQueryDto.cs
 */
export interface JobOverviewDto {
  key: string;
  scheduleKind: JobScheduleKind;
  /** 0 for daily jobs */
  scheduleDayOfMonth: number;
  /** 'HH:mm', hotel's local time */
  scheduleTime: string;
  isRunning: boolean;
  nextRunAtUtc: string;
  lastRun?: JobRunDto | null;
  lastSuccessAtUtc?: string | null;
}

// === COMMANDS (WRITE) ===

/**
 * Response for POST /Jobs/{key}/run
 * Corresponds to: RunJobResultDto (RunJobCommand.cs)
 */
export interface RunJobResultDto {
  runId: number;
}
