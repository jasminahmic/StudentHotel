import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { Subject, debounceTime } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import {
  ListRoomsQueryDto,
  ListRoomsRequest,
  ROOM_OCCUPANCY_KEYS,
  RoomOccupancy
} from '../../../api-services/rooms/rooms-api.models';
import { RoomsApiService } from '../../../api-services/rooms/rooms-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { ToasterService } from '../../../core/services/toaster.service';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { ROOM_CONSTRAINTS } from '../../admin/accommodation/rooms/services/room-form.service';

/**
 * Rooms list, used in two areas:
 * - admin (/admin/rooms): route data { canManage: true } shows New / Edit / Delete
 * - reception (/reception/rooms): read-only overview of free beds
 * The backend checks the same thing: only the admin may change rooms.
 */
@Component({
  selector: 'app-rooms',
  standalone: false,
  templateUrl: './rooms.component.html',
  styleUrl: './rooms.component.scss'
})
export class RoomsComponent
  extends BaseListPagedComponent<ListRoomsQueryDto, ListRoomsRequest>
  implements OnInit {

  private api = inject(RoomsApiService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private dialogHelper = inject(DialogHelperService);
  private destroyRef = inject(DestroyRef);

  typedFilterChange$ = new Subject<void>();

  /** true in the admin area; reception only looks at the rooms. */
  canManage = this.route.snapshot.data['canManage'] === true;

  displayedColumns: string[] = [
    'roomNumber',
    'floor',
    'capacity',
    'freeBeds',
    'hasPrivateBathroom',
    'isActive',
    'actions'
  ];

  occupancyOptions = [RoomOccupancy.HasFreeBed, RoomOccupancy.Full, RoomOccupancy.Empty];
  occupancyKeys = ROOM_OCCUPANCY_KEYS;

  // Options for the capacity filter: 1..6 beds
  capacityOptions = Array.from(
    { length: ROOM_CONSTRAINTS.capacityMax },
    (_, i) => i + ROOM_CONSTRAINTS.capacityMin
  );

  constructor() {
    super();
    this.request = new ListRoomsRequest();
    this.request.paging.pageSize = 10;
    // Same as the backend default; the table header shows the arrow on "Floor"
    this.request.sortBy = 'floor';
    this.request.sortDescending = false;
  }

  ngOnInit(): void {
    // Text/number filters reload 400 ms after the user stops typing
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
        this.stopLoading(this.translate.instant('ROOMS.ERROR_LOAD'));
        console.error('Load rooms error:', err);
      }
    });
  }

  // === Filters ===

  get hasFilters(): boolean {
    const r = this.request;
    return !!r.search || r.floor != null || r.capacity != null
      || r.hasPrivateBathroom != null || r.isActive != null || r.occupancy != null;
  }

  /** Any filter changed -> start again from page 1. */
  onFilterChange(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onClearFilters(): void {
    this.request.search = null;
    this.request.floor = null;
    this.request.capacity = null;
    this.request.hasPrivateBathroom = null;
    this.request.isActive = null;
    this.request.occupancy = null;
    this.onFilterChange();
  }

  // === UI Actions ===

  onCreate(): void {
    this.router.navigate(['/admin/rooms/add']);
  }

  /** Room details of the current area (/admin/rooms/5 or /reception/rooms/5). */
  onDetails(room: ListRoomsQueryDto): void {
    this.router.navigate([room.id], { relativeTo: this.route });
  }

  onEdit(room: ListRoomsQueryDto): void {
    this.router.navigate(['/admin/rooms', room.id, 'edit']);
  }

  onDelete(room: ListRoomsQueryDto): void {
    this.dialogHelper.confirmDelete(room.roomNumber, 'ROOMS.DIALOGS.DELETE_MESSAGE').subscribe(result => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDelete(room);
      }
    });
  }

  private performDelete(room: ListRoomsQueryDto): void {
    this.startLoading();

    this.api.delete(room.id).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('ROOMS.DIALOGS.SUCCESS_DELETE'));
        // If the last room on the page was deleted, go one page back
        if (this.items.length === 1 && this.paging.page > 1) {
          this.paging.page--;
        }
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();
        // Students live in the room -> say why, not just "error"
        const messageKey = err.error?.code === 'rooms.has_students'
          ? 'ROOMS.DIALOGS.ERROR_DELETE_HAS_STUDENTS'
          : 'ROOMS.DIALOGS.ERROR_DELETE';
        this.dialogHelper.showError('DIALOGS.TITLES.ERROR', messageKey).subscribe();
        console.error('Delete room error:', err);
      }
    });
  }
}
