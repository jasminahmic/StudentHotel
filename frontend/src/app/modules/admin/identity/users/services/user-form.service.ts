import { Injectable, inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { GetUserByIdQueryDto } from '../../../../../api-services/users/users-api.models';
import { UsersApiService } from '../../../../../api-services/users/users-api.service';
import { emailExistsValidator } from '../validators/email-exists.validator';

/**
 * Same limits as StudentHotelUserEntity.Constraints on the backend.
 */
export const USER_CONSTRAINTS = {
  nameMaxLength: 50,
  emailMaxLength: 200,
};

/**
 * Creates the user form (add and edit) and turns validation errors into translation keys.
 */
@Injectable()
export class UserFormService {
  private fb = inject(FormBuilder);
  private api = inject(UsersApiService);

  /**
   * If a user is given, the form is pre-filled (edit mode).
   */
  createUserForm(user?: GetUserByIdQueryDto): FormGroup {
    const c = USER_CONSTRAINTS;

    return this.fb.group({
      firstname: [user?.firstname ?? '', [Validators.required, Validators.maxLength(c.nameMaxLength)]],
      lastname: [user?.lastname ?? '', [Validators.required, Validators.maxLength(c.nameMaxLength)]],
      email: [
        user?.email ?? '',
        {
          validators: [Validators.required, Validators.email, Validators.maxLength(c.emailMaxLength)],
          asyncValidators: [emailExistsValidator(this.api, user?.id)]
        }
      ],
      role: [user?.role ?? null, [Validators.required]],
      isEnabled: [user?.isEnabled ?? true]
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
    if (e['email']) return { key: 'VALIDATION.EMAIL' };
    if (e['maxlength']) return { key: 'VALIDATION.MAX_LENGTH', params: { max: e['maxlength'].requiredLength } };
    if (e['emailTaken']) return { key: 'USERS.FORM.EMAIL_TAKEN' };

    return { key: 'VALIDATION.CUSTOM' };
  }
}
