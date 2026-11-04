import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { Subject, debounceTime } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import {
  CONTRACT_STATUS_KEYS,
  ContractStatus,
  ListContractsQueryDto,
  ListContractsRequest
} from '../../../api-services/contracts/contracts-api.models';
import { ContractsApiService } from '../../../api-services/contracts/contracts-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { MoveOutDialogComponent, MoveOutDialogData } from './move-out-dialog/move-out-dialog.component';
import { NetworkStatusService } from '../../../core/services/offline/network-status.service';
import { OfflineQueueService } from '../../../core/services/offline/offline-queue.service';

/**
 * Contracts list. The same page is used in the admin and the reception area
 * (/admin/contracts and /reception/contracts), so links are relative to the current route.
 */
@Component({
  selector: 'app-contracts',
  standalone: false,
  templateUrl: './contracts.component.html',
  styleUrl: './contracts.component.scss'
})
export class ContractsComponent
  extends BaseListPagedComponent<ListContractsQueryDto, ListContractsRequest>
  implements OnInit {

  private api = inject(ContractsApiService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private translate = inject(TranslateService);
  private dialog = inject(MatDialog);
  private destroyRef = inject(DestroyRef);

  /** Story #18 (PWA): online state and changes waiting to sync. */
  network = inject(NetworkStatusService);
  offlineQueue = inject(OfflineQueueService);

  typedFilterChange$ = new Subject<void>();

  displayedColumns: string[] = [
    'student',
    'roomNumber',
    'startDate',
    'plannedEndDate',
    'status',
    'actions'
  ];

  statusOptions = [ContractStatus.Active, ContractStatus.Ended];
  statusKeys = CONTRACT_STATUS_KEYS;
  ContractStatus = ContractStatus;

  constructor() {
    super();
    this.request = new ListContractsRequest();
    this.request.paging.pageSize = 10;
    // Reception mostly needs the students who live here now, newest move-ins first
    this.request.status = ContractStatus.Active;
    this.request.sortBy = 'startDate';
    this.request.sortDescending = true;
  }

  ngOnInit(): void {
    // Text/number filters reload 400 ms after the user stops typing
    this.typedFilterChange$
      .pipe(debounceTime(400), takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.onFilterChange());

    // Story #18: reload after offline changes were sent to the server
    this.offlineQueue.synced$
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.loadPagedData());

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
        this.stopLoading(this.translate.instant('CONTRACTS.ERROR_LOAD'));
        console.error('Load contracts error:', err);
      }
    });
  }

  // === Filters ===

  get hasFilters(): boolean {
    const r = this.request;
    return !!r.search || r.status != null || r.floor != null;
  }

  /** Any filter changed -> start again from page 1. */
  onFilterChange(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onClearFilters(): void {
    this.request.search = null;
    this.request.status = null;
    this.request.floor = null;
    this.onFilterChange();
  }

  /** Table rows are untyped in the template, so the lookup goes through a typed method. */
  statusKey(status: ContractStatus): string {
    return this.statusKeys[status];
  }

  // === UI Actions ===

  onMoveIn(): void {
    this.router.navigate(['move-in'], { relativeTo: this.route });
  }

  /** Room details of the current area (/admin/rooms/5 or /reception/rooms/5). */
  onOpenRoom(contract: ListContractsQueryDto): void {
    this.router.navigate(['../rooms', contract.roomId], { relativeTo: this.route });
  }

  onMoveOut(contract: ListContractsQueryDto): void {
    const data: MoveOutDialogData = {
      contractId: contract.id,
      studentName: contract.studentName,
      studentEmail: contract.studentEmail,
      roomNumber: contract.roomNumber,
      startDate: contract.startDate
    };

    this.dialog
      .open(MoveOutDialogComponent, { data, width: '480px', maxWidth: '95vw' })
      .afterClosed()
      .subscribe(changed => {
        if (changed) {
          // With the "Active" filter the row disappears; go back a page if it was the last one
          if (this.request.status === ContractStatus.Active && this.items.length === 1 && this.paging.page > 1) {
            this.paging.page--;
          }
          this.loadPagedData();
        }
      });
  }
}
