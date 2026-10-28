import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { TranslateService } from '@ngx-translate/core';
import { BaseFormComponent } from '../../../../../core/components/base-classes/base-form-component';
import {
  CreateUserCommandDto,
  GetUserByIdQueryDto,
  USER_ROLE_KEYS,
  UpsertUserCommand,
  UserRole
} from '../../../../../api-services/users/users-api.models';
import { UsersApiService } from '../../../../../api-services/users/users-api.service';
import { ToasterService } from '../../../../../core/services/toaster.service';
import { CurrentUserService } from '../../../../../core/services/auth/current-user.service';
import { USER_CONSTRAINTS, UserFormService } from '../services/user-form.service';

/** Backend business-rule codes (ErrorDto.code) -> translation keys */
const SELF_ERROR_KEYS: Record<string, string> = {
  'users.self_disable': 'USERS.FORM.SELF_DISABLE',
  'users.self_role': 'USERS.FORM.SELF_ROLE',
  'users.has_contract': 'USERS.FORM.HAS_CONTRACT',
};

/**
 * Add and edit user page.
 * /admin/users/add        -> add mode (the backend sends the activation e-mail)
 * /admin/users/:id/edit   -> edit mode
 */
@Component({
  selector: 'app-user-upsert',
  standalone: false,
  templateUrl: './user-upsert.component.html',
  // Same look as the room form
  styleUrls: ['../../../accommodation/rooms/room-upsert/room-upsert.component.scss', './user-upsert.component.scss'],
  providers: [UserFormService]
})
export class UserUpsertComponent
  extends BaseFormComponent<GetUserByIdQueryDto>
  implements OnInit {

  private api = inject(UsersApiService);
  private formService = inject(UserFormService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private currentUser = inject(CurrentUserService);

  userId: number | null = null;

  readonly roleKeys = USER_ROLE_KEYS;
  readonly roleOptions = [UserRole.Admin, UserRole.Receptionist, UserRole.Student, UserRole.KitchenStaff];
  readonly nameMaxLength = USER_CONSTRAINTS.nameMaxLength;

  /** Editing my own account: role and "enabled" are locked, so I cannot lock myself out. */
  get isMe(): boolean {
    return this.userId !== null && this.userId === this.currentUser.snapshot?.userId;
  }

  ngOnInit(): void {
    const id = this.route.snapshot.params['id'];
    this.userId = id ? +id : null;

    this.initForm(this.userId !== null);
  }

  protected override initForm(isEdit: boolean): void {
    super.initForm(isEdit); // in edit mode this calls loadData()
    if (!isEdit) {
      this.form = this.formService.createUserForm();
    }
  }

  protected loadData(): void {
    this.startLoading();

    this.api.getById(this.userId!).subscribe({
      next: (user) => {
        this.model = user;
        this.form = this.formService.createUserForm(user);
        if (this.isMe) {
          this.form.get('role')?.disable();
          this.form.get('isEnabled')?.disable();
        }
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading();
        this.toaster.error(this.translate.instant('USERS.ERROR_NOT_FOUND'));
        console.error('Load user error:', err);
        this.router.navigate(['/admin/users']);
      }
    });
  }

  protected save(): void {
    // pending = async validator ("e-mail exists") still running
    if (this.form.invalid || this.form.pending || this.isLoading) {
      return;
    }

    this.startLoading();

    // getRawValue() also returns the disabled controls (role, isEnabled when editing myself)
    const v = this.form.getRawValue();
    const command: UpsertUserCommand = {
      firstname: v.firstname.trim(),
      lastname: v.lastname.trim(),
      email: v.email.trim(),
      role: v.role,
      isEnabled: v.isEnabled
    };

    if (this.isEditMode) {
      this.api.update(this.userId!, command).subscribe({
        next: () => this.onSaved('USERS.DIALOGS.SUCCESS_UPDATE'),
        error: (err: HttpErrorResponse) => this.onSaveError(err)
      });
    } else {
      this.api.create(command).subscribe({
        next: (result: CreateUserCommandDto) => {
          if (result.activationEmailSent) {
            this.onSaved('USERS.DIALOGS.SUCCESS_CREATE', { email: command.email });
          } else {
            // User is saved, only the e-mail failed -> the admin can resend it from the list
            this.stopLoading();
            this.toaster.warning(this.translate.instant('USERS.DIALOGS.CREATED_EMAIL_FAILED'), 8000);
            this.router.navigate(['/admin/users']);
          }
        },
        error: (err: HttpErrorResponse) => this.onSaveError(err)
      });
    }
  }

  private onSaved(messageKey: string, params?: object): void {
    this.stopLoading();
    this.toaster.success(this.translate.instant(messageKey, params));
    this.router.navigate(['/admin/users']);
  }

  private onSaveError(err: HttpErrorResponse): void {
    const selfErrorKey = SELF_ERROR_KEYS[err.error?.code];
    if (err.status === 409 && selfErrorKey) {
      this.stopLoading(this.translate.instant(selfErrorKey));
      return;
    }
    // Other 409 = someone saved the same e-mail in the meantime (backend check)
    if (err.status === 409) {
      this.form.get('email')?.setErrors({ emailTaken: true });
      this.stopLoading();
      return;
    }
    this.stopLoading(this.translate.instant(
      this.isEditMode ? 'USERS.DIALOGS.ERROR_UPDATE' : 'USERS.DIALOGS.ERROR_CREATE'
    ));
    console.error('Save user error:', err);
  }

  onCancel(): void {
    this.router.navigate(['/admin/users']);
  }

  getError(controlName: string) {
    return this.formService.getError(this.form, controlName);
  }
}
