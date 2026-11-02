import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Subject, debounceTime } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import {
  ABSENCE_STATUS_KEYS,
  AbsenceStatus,
  ListAbsenceNoticesQueryDto,
  ListAbsenceNoticesRequest
} from '../../../api-services/absence-notices/absence-notices-api.models';
import { AbsenceNoticesApiService } from '../../../api-services/absence-notices/absence-notices-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';

/**
 * Absences (/admin/absences and /reception/absences): read-only list of students' absence
 * notices. Opens on who is away today, soonest return first; the status filter shows
 * upcoming and finished absences too.
 */
@Component({
  selector: 'app-absences',
  standalone: false,
  templateUrl: './absences.component.html',
  styleUrl: './absences.component.scss'
})
export class AbsencesComponent
  extends BaseListPagedComponent<ListAbsenceNoticesQueryDto, ListAbsenceNoticesRequest>
  implements OnInit {

  private api = inject(AbsenceNoticesApiService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  typedFilterChange$ = new Subject<void>();

  displayedColumns: string[] = [
    'student',
    'roomNumber',
    'leaveDate',
    'returnDate',
    'status',
    'note'
  ];

  statuses = [AbsenceStatus.Away, AbsenceStatus.Upcoming, AbsenceStatus.Finished];
  statusKeys = ABSENCE_STATUS_KEYS;

  constructor() {
    super();
    this.request = new ListAbsenceNoticesRequest();
    this.request.paging.pageSize = 10;
    this.request.status = AbsenceStatus.Away;
    this.request.sortBy = 'returnDate';
    this.request.sortDescending = false;
  }

  ngOnInit(): void {
    // The typed filters reload 400 ms after the user stops typing
    this.typedFilterChange$
      .pipe(debounceTime(400), takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.onFilterChange());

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
        this.stopLoading(this.translate.instant('ABSENCES.ERROR_LOAD'));
        console.error('Load absences error:', err);
      }
    });
  }

  statusKey(a: ListAbsenceNoticesQueryDto): string {
    return ABSENCE_STATUS_KEYS[a.status];
  }

  /** CSS class of the status chip. */
  statusClass(a: ListAbsenceNoticesQueryDto): string {
    return AbsenceStatus[a.status].toLowerCase();
  }

  // === Filters ===

  /** "Away today" is the page's starting point, so it does not count as a filter. */
  get hasFilters(): boolean {
    const r = this.request;
    return !!r.search || r.floor != null || r.status !== AbsenceStatus.Away;
  }

  /** Any filter changed -> start again from page 1. */
  onFilterChange(): void {
    this.paging.page = 1;
    this.loadPagedData();
  }

  onClearFilters(): void {
    this.request.search = null;
    this.request.floor = null;
    this.request.status = AbsenceStatus.Away;
    this.onFilterChange();
  }
}
