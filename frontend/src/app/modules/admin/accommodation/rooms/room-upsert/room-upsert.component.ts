import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import { BaseFormComponent } from '../../../../../core/components/base-classes/base-form-component';
import { GetRoomByIdQueryDto, UpsertRoomCommand } from '../../../../../api-services/rooms/rooms-api.models';
import { RoomsApiService } from '../../../../../api-services/rooms/rooms-api.service';
import { ToasterService } from '../../../../../core/services/toaster.service';
import { ROOM_CONSTRAINTS, RoomFormService } from '../services/room-form.service';

/**
 * Add and edit room page.
 * /admin/rooms/add        -> add mode
 * /admin/rooms/:id/edit   -> edit mode
 */
@Component({
  selector: 'app-room-upsert',
  standalone: false,
  templateUrl: './room-upsert.component.html',
  styleUrl: './room-upsert.component.scss',
  providers: [RoomFormService]
})
export class RoomUpsertComponent
  extends BaseFormComponent<GetRoomByIdQueryDto>
  implements OnInit {

  private api = inject(RoomsApiService);
  private formService = inject(RoomFormService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  roomId: number | null = null;

  capacityOptions = Array.from(
    { length: ROOM_CONSTRAINTS.capacityMax },
    (_, i) => i + ROOM_CONSTRAINTS.capacityMin
  );
  noteMaxLength = ROOM_CONSTRAINTS.noteMaxLength;

  ngOnInit(): void {
    const id = this.route.snapshot.params['id'];
    this.roomId = id ? +id : null;

    this.initForm(this.roomId !== null);
  }

  protected override initForm(isEdit: boolean): void {
    super.initForm(isEdit); // in edit mode this calls loadData()
    if (!isEdit) {
      this.form = this.formService.createRoomForm();
    }
  }

  protected loadData(): void {
    this.startLoading();

    this.api.getById(this.roomId!).subscribe({
      next: (room) => {
        this.model = room;
        this.form = this.formService.createRoomForm(room);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading();
        this.toaster.error(this.translate.instant('ROOMS.ERROR_NOT_FOUND'));
        console.error('Load room error:', err);
        this.router.navigate(['/admin/rooms']);
      }
    });
  }

  protected save(): void {
    // pending = async validator ("room number exists") still running
    if (this.form.invalid || this.form.pending || this.isLoading) {
      return;
    }

    this.startLoading();

    const v = this.form.value;
    const command: UpsertRoomCommand = {
      roomNumber: v.roomNumber.trim(),
      floor: Number(v.floor),
      capacity: Number(v.capacity),
      hasPrivateBathroom: v.hasPrivateBathroom,
      isActive: v.isActive,
      note: v.note?.trim() || null
    };

    const request$: Observable<unknown> = this.isEditMode
      ? this.api.update(this.roomId!, command)
      : this.api.create(command);

    request$.subscribe({
      next: () => {
        this.stopLoading();
        this.toaster.success(this.translate.instant(
          this.isEditMode ? 'ROOMS.DIALOGS.SUCCESS_UPDATE' : 'ROOMS.DIALOGS.SUCCESS_CREATE'
        ));
        this.router.navigate(['/admin/rooms']);
      },
      error: (err: HttpErrorResponse) => {
        // Fewer beds than students living in the room
        if (err.status === 409 && err.error?.code === 'rooms.capacity_below_occupied') {
          this.form.get('capacity')?.setErrors({ belowOccupied: true });
          this.stopLoading(this.translate.instant('ROOMS.FORM.CAPACITY_BELOW_OCCUPIED'));
          return;
        }
        // 409 = someone saved the same room number in the meantime (backend check)
        if (err.status === 409) {
          this.form.get('roomNumber')?.setErrors({ roomNumberTaken: true });
          this.stopLoading();
          return;
        }
        this.stopLoading(this.translate.instant(
          this.isEditMode ? 'ROOMS.DIALOGS.ERROR_UPDATE' : 'ROOMS.DIALOGS.ERROR_CREATE'
        ));
        console.error('Save room error:', err);
      }
    });
  }

  onCancel(): void {
    this.router.navigate(['/admin/rooms']);
  }

  getError(controlName: string) {
    return this.formService.getError(this.form, controlName);
  }
}
