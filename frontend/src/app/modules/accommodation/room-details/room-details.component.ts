import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Location } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { RoomsApiService } from '../../../api-services/rooms/rooms-api.service';
import { RoomDetailsDto, RoomResidentDto } from '../../../api-services/rooms/rooms-api.models';
import {
  MoveOutDialogComponent,
  MoveOutDialogData
} from '../contracts/move-out-dialog/move-out-dialog.component';
import { NetworkStatusService } from '../../../core/services/offline/network-status.service';
import { OfflineQueueService } from '../../../core/services/offline/offline-queue.service';

/**
 * Room details: the room, the students living in it (with move-out) and its past contracts.
 * Used in the admin and the reception area (.../rooms/:id), so links are relative.
 */
@Component({
  selector: 'app-room-details',
  standalone: false,
  templateUrl: './room-details.component.html',
  styleUrl: './room-details.component.scss'
})
export class RoomDetailsComponent extends BaseComponent implements OnInit {
  private api = inject(RoomsApiService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private location = inject(Location);
  private dialog = inject(MatDialog);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  /** Story #18 (PWA): online state and changes waiting to sync. */
  network = inject(NetworkStatusService);
  offlineQueue = inject(OfflineQueueService);

  room?: RoomDetailsDto;
  private roomId!: number;

  /** Same as GetRoomDetailsQuery.MaxPastContracts on the backend. */
  maxPastContracts = 20;

  ngOnInit(): void {
    this.roomId = Number(this.route.snapshot.paramMap.get('id'));
    this.loadRoom();

    // Story #18: reload after offline changes were sent to the server
    this.offlineQueue.synced$
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.loadRoom());
  }

  private loadRoom(): void {
    this.startLoading();

    this.api.details(this.roomId).subscribe({
      next: (room) => {
        this.room = room;
        this.stopLoading();
      },
      error: (err) => {
        const key = err.status === 404 ? 'ROOMS.ERROR_NOT_FOUND' : 'ROOMS.DETAILS.ERROR_LOAD';
        this.stopLoading(this.translate.instant(key));
        console.error('Load room details error:', err);
      }
    });
  }

  /** One entry per bed: true = taken. Drives the bed icons in the header. */
  get beds(): boolean[] {
    if (!this.room) return [];
    return Array.from({ length: this.room.capacity }, (_, i) => i < this.room!.residents.length);
  }

  get canMoveIn(): boolean {
    return !!this.room && this.room.isActive && this.room.freeBeds > 0;
  }

  // === UI Actions ===

  onMoveOut(resident: RoomResidentDto): void {
    const data: MoveOutDialogData = {
      contractId: resident.contractId,
      studentName: resident.studentName,
      studentEmail: resident.studentEmail,
      roomNumber: this.room!.roomNumber,
      startDate: resident.startDate
    };

    this.dialog
      .open(MoveOutDialogComponent, { data, width: '480px', maxWidth: '95vw' })
      .afterClosed()
      .subscribe(changed => {
        if (changed) {
          this.loadRoom();
        }
      });
  }

  /** Move-in form of the current area with this room already picked. */
  onMoveIn(): void {
    this.router.navigate(['../../contracts/move-in'], {
      relativeTo: this.route,
      queryParams: { roomId: this.roomId }
    });
  }

  /** Back to wherever the user came from (rooms list or contracts list). */
  onBack(): void {
    this.location.back();
  }
}
