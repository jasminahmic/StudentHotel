import { JobRunDto, JobRunStatus, jobTranslationKey } from '../../../api-services/jobs/jobs-api.models';

/**
 * Small helpers shared by the job card and the history table.
 */

/** Translation key + params of what a run did, e.g. "12 created, 3 already existed". */
export function jobResultText(run: JobRunDto): { key: string; params: Record<string, number> } | null {
  if (run.status !== JobRunStatus.Succeeded) {
    return null;
  }

  return {
    key: `JOBS.RESULT.${jobTranslationKey(run.jobKey)}`,
    params: { processed: run.itemsProcessed, skipped: run.itemsSkipped, failed: run.itemsFailed },
  };
}

/** How long a run took, e.g. "< 1 s", "4 s", "2 min 5 s". Empty while it is still running. */
export function jobDurationText(run: JobRunDto): string {
  if (!run.finishedAtUtc) {
    return '';
  }

  const seconds = Math.round((new Date(run.finishedAtUtc).getTime() - new Date(run.startedAtUtc).getTime()) / 1000);

  if (seconds < 1) {
    return '< 1 s';
  }
  if (seconds < 60) {
    return `${seconds} s`;
  }
  return `${Math.floor(seconds / 60)} min ${seconds % 60} s`;
}
