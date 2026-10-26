import { AbstractControl, AsyncValidatorFn, ValidationErrors } from '@angular/forms';
import { Observable, of, timer } from 'rxjs';
import { catchError, map, switchMap } from 'rxjs/operators';
import { RoomsApiService } from '../../../../../api-services/rooms/rooms-api.service';

/**
 * Async validator: asks the backend whether the room number is already used.
 * Sets the error { roomNumberTaken: true } on the control.
 *
 * How the wait works: Angular unsubscribes from the previous check when the user
 * types again, so with timer(400) the request is sent only after 400 ms without typing.
 *
 * @param excludeId in edit mode the room being edited (its own number is not "taken")
 */
export function roomNumberExistsValidator(
  api: RoomsApiService,
  excludeId?: number | null
): AsyncValidatorFn {
  return (control: AbstractControl): Observable<ValidationErrors | null> => {
    const value = (control.value ?? '').toString().trim();
    if (!value) {
      return of(null); // empty value is handled by Validators.required
    }

    return timer(400).pipe(
      switchMap(() => api.roomNumberExists(value, excludeId)),
      map(exists => (exists ? { roomNumberTaken: true } : null)),
      // If the check fails (e.g. network), do not block the form - the backend checks again on save
      catchError(() => of(null))
    );
  };
}
