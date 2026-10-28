import { Injectable, inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { GetRoomByIdQueryDto } from '../../../../../api-services/rooms/rooms-api.models';
import { RoomsApiService } from '../../../../../api-services/rooms/rooms-api.service';
import { roomNumberExistsValidator } from '../validators/room-number-exists.validator';

/**
 * Same limits as RoomEntity.Constraints on the backend.
 */
export const ROOM_CONSTRAINTS = {
  roomNumberMaxLength: 10,
  roomNumberPattern: /^[A-Za-z0-9-]+$/,
  floorMin: 0,
  floorMax: 20,
  capacityMin: 1,
  capacityMax: 6,
  noteMaxLength: 500,
};

/**
 * Creates the room form (add and edit) and turns validation errors into translation keys.
 */
@Injectable()
export class RoomFormService {
  private fb = inject(FormBuilder);
  private api = inject(RoomsApiService);

  /**
   * If a room is given, the form is pre-filled (edit mode).
   */
  createRoomForm(room?: GetRoomByIdQueryDto): FormGroup {
    const c = ROOM_CONSTRAINTS;

    return this.fb.group({
      roomNumber: [
        room?.roomNumber ?? '',
        {
          validators: [
            Validators.required,
            Validators.maxLength(c.roomNumberMaxLength),
            Validators.pattern(c.roomNumberPattern)
          ],
          asyncValidators: [roomNumberExistsValidator(this.api, room?.id)]
        }
      ],
      floor: [
        room?.floor ?? 1,
        [Validators.required, Validators.min(c.floorMin), Validators.max(c.floorMax), Validators.pattern(/^\d+$/)]
      ],
      capacity: [
        room?.capacity ?? 2,
        [Validators.required, Validators.min(c.capacityMin), Validators.max(c.capacityMax)]
      ],
      hasPrivateBathroom: [room?.hasPrivateBathroom ?? false],
      isActive: [room?.isActive ?? true],
      note: [room?.note ?? '', [Validators.maxLength(c.noteMaxLength)]]
    });
  }

  /**
   * Returns { key, params } for the translate pipe, or null when the control is fine.
   */
  getError(form: FormGroup, controlName: string): { key: string; params?: any } | null {
    const control = form.get(controlName);
    if (!control || !control.errors || !control.touched) {
      return null;
    }

    const e = control.errors;

    if (e['required']) return { key: 'VALIDATION.REQUIRED' };
    if (e['maxlength']) return { key: 'VALIDATION.MAX_LENGTH', params: { max: e['maxlength'].requiredLength } };
    if (e['min']) return { key: 'VALIDATION.MIN_VALUE', params: { min: e['min'].min } };
    if (e['max']) return { key: 'VALIDATION.MAX_VALUE', params: { max: e['max'].max } };
    if (e['pattern']) {
      return controlName === 'roomNumber'
        ? { key: 'ROOMS.FORM.ROOM_NUMBER_PATTERN' }
        : { key: 'VALIDATION.INTEGER' };
    }
    if (e['roomNumberTaken']) return { key: 'ROOMS.FORM.ROOM_NUMBER_TAKEN' };
    if (e['belowOccupied']) return { key: 'ROOMS.FORM.CAPACITY_BELOW_OCCUPIED' };

    return { key: 'VALIDATION.CUSTOM' };
  }
}
