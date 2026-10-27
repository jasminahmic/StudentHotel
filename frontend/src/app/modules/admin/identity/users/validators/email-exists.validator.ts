import { AbstractControl, AsyncValidatorFn, ValidationErrors } from '@angular/forms';
import { Observable, of, timer } from 'rxjs';
import { catchError, map, switchMap } from 'rxjs/operators';
import { UsersApiService } from '../../../../../api-services/users/users-api.service';

/**
 * Async validator: asks the backend whether the e-mail is already used by another user.
 * Sets the error { emailTaken: true } on the control.
 *
 * How the wait works: Angular unsubscribes from the previous check when the user
 * types again, so with timer(400) the request is sent only after 400 ms without typing.
 *
 * @param excludeId in edit mode the user being edited (their own e-mail is not "taken")
 */
export function emailExistsValidator(
  api: UsersApiService,
  excludeId?: number | null
): AsyncValidatorFn {
  return (control: AbstractControl): Observable<ValidationErrors | null> => {
    const value = (control.value ?? '').toString().trim();
    // Empty or invalid e-mail is handled by the sync validators (async ones run only when those pass)
    if (!value) {
      return of(null);
    }

    return timer(400).pipe(
      switchMap(() => api.emailExists(value, excludeId)),
      map(exists => (exists ? { emailTaken: true } : null)),
      // If the check fails (e.g. network), do not block the form - the backend checks again on save
      catchError(() => of(null))
    );
  };
}
