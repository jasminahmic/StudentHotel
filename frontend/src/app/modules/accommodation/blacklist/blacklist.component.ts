import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { Subject, debounceTime } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import {
  BLACKLIST_CATEGORIES,
  BLACKLIST_CATEGORY_KEYS,
  BlacklistCategory,
  ListBlacklistEntriesQueryDto,
  ListBlacklistEntriesRequest
} from '../../../api-services/blacklist/blacklist-api.models';
import { BlacklistApiService } from '../../../api-services/blacklist/blacklist-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { ToasterService } from '../../../core/services/toaster.service';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { MoveInFormService } from '../contracts/services/move-in-form.service';
import { NetworkStatusService } from '../../../core/services/offline/network-status.service';
import { LiftBlacklistDialogComponent, LiftBlacklistDialogData } from './lift-blacklist-dialog/lift-blacklist-dialog.component';

/**
 * Blacklist, used in two areas (/admin/blacklist and /reception/blacklist).
 * Both can add, edit and lift entries; route data { canDelete: true } (admin)
 * also shows Delete for an entry added by mistake. The backend checks the same.
 */
@Component({
  selector: 'app-blacklist',
  standalone: false,
  templateUrl: './blacklist.component.html',
  styleUrl: './blacklist.component.scss'
})
export class BlacklistComponent
  extends BaseListPagedComponent<ListBlacklistEntriesQueryDto, ListBlacklistEntriesRequest>
  implements OnInit {

  private api = inject(BlacklistApiService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private dialogHelper = inject(DialogHelperService);
  private dialog = inject(MatDialog);
  private destroyRef = inject(DestroyRef);
  /** Story #18 (PWA): this page needs the server, so saving is off while offline. */
  network = inject(NetworkStatusService);

  typedFilterChange$ = new Subject<void>();

  canDelete = this.route.snapshot.data['canDelete'] === true;

  displayedColumns = ['student', 'category', 'reason', 'addedAt', 'status', 'actions'];

  categories = BLACKLIST_CATEGORIES;
  categoryKeys = BLACKLIST_CATEGORY_KEYS;

  // Date pickers work with Date; the request gets 'yyyy-MM-dd'
  addedFrom: Date | null = null;
  addedTo: Date | null = null;
  today = MoveInFormService.today();

  constructor() {
    super();
    this.request = new ListBlacklistEntriesRequest();
    this.request.paging.pageSize = 10;
    // Active entries are the ones that matter at the desk; history is one click away
    this.request.isActive = true;
    this.request.sortBy = 'student';
    this.request.sortDescending = false;
  }

  ngOnInit(): void {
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
        this.stopLoading(this.translate.instant('BLACKLIST.ERROR_LOAD'));
        console.error('Load blacklist error:', err);
      }
    });
  }

  /** Table rows are untyped in the template, so the lookup is done here. */
  categoryKey(category: BlacklistCategory): string {
    return BLACKLIST_CATEGORY_KEYS[category];
  }

  // === Filters (5) ===

  get hasFilters(): boolean {
    const r = this.request;
    return !!r.search || r.category != null || r.isActive != null
      || this.addedFrom != null || this.addedTo != null;
  }

  onFilterChange(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onDateChange(): void {
    this.request.addedFrom = this.addedFrom ? MoveInFormService.toDateOnly(this.addedFrom) : null;
    this.request.addedTo = this.addedTo ? MoveInFormService.toDateOnly(this.addedTo) : null;
    this.onFilterChange();
  }

  onClearFilters(): void {
    this.request.search = null;
    this.request.category = null;
    this.request.isActive = null;
    this.addedFrom = null;
    this.addedTo = null;
    this.request.addedFrom = null;
    this.request.addedTo = null;
    this.onFilterChange();
  }

  // === UI Actions ===

  onCreate(): void {
    this.router.navigate(['add'], { relativeTo: this.route });
  }

  onEdit(entry: ListBlacklistEntriesQueryDto): void {
    this.router.navigate([entry.id, 'edit'], { relativeTo: this.route });
  }

  onLift(entry: ListBlacklistEntriesQueryDto): void {
    const data: LiftBlacklistDialogData = {
      id: entry.id,
      studentName: entry.studentName,
      studentEmail: entry.studentEmail,
      category: entry.category,
      reason: entry.reason
    };

    this.dialog
      .open(LiftBlacklistDialogComponent, { data, width: '480px', maxWidth: '95vw' })
      .afterClosed()
      .subscribe(changed => {
        if (changed) {
          // With the "Active" filter the row disappears; go back a page if it was the last one
          if (this.request.isActive === true && this.items.length === 1 && this.paging.page > 1) {
            this.paging.page--;
          }
          this.loadPagedData();
        }
      });
  }

  onDelete(entry: ListBlacklistEntriesQueryDto): void {
    this.dialogHelper.confirmDelete(entry.studentName, 'BLACKLIST.DIALOGS.DELETE_MESSAGE').subscribe(result => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDelete(entry);
      }
    });
  }

  private performDelete(entry: ListBlacklistEntriesQueryDto): void {
    this.startLoading();

    this.api.delete(entry.id).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('BLACKLIST.DIALOGS.SUCCESS_DELETE'));
        if (this.items.length === 1 && this.paging.page > 1) {
          this.paging.page--;
        }
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();
        this.dialogHelper.showError('DIALOGS.TITLES.ERROR', 'BLACKLIST.DIALOGS.ERROR_DELETE').subscribe();
        console.error('Delete blacklist entry error:', err);
      }
    });
  }
}
