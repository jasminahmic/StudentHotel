import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import { Subject, debounceTime } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import {
  ListUsersQueryDto,
  ListUsersRequest,
  USER_ROLE_KEYS,
  USER_STATUS_KEYS,
  UserRole,
  UserStatus
} from '../../../../api-services/users/users-api.models';
import { UsersApiService } from '../../../../api-services/users/users-api.service';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { ToasterService } from '../../../../core/services/toaster.service';
import { CurrentUserService } from '../../../../core/services/auth/current-user.service';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';

@Component({
  selector: 'app-users',
  standalone: false,
  templateUrl: './users.component.html',
  // Same look as the rooms list, plus a few user-specific styles
  styleUrls: ['../../../accommodation/rooms/rooms.component.scss', './users.component.scss']
})
export class UsersComponent
  extends BaseListPagedComponent<ListUsersQueryDto, ListUsersRequest>
  implements OnInit {

  private api = inject(UsersApiService);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private dialogHelper = inject(DialogHelperService);
  private currentUser = inject(CurrentUserService);
  private destroyRef = inject(DestroyRef);

  typedFilterChange$ = new Subject<void>();

  readonly UserStatus = UserStatus;
  readonly roleKeys = USER_ROLE_KEYS;
  readonly statusKeys = USER_STATUS_KEYS;
  readonly roleOptions = [UserRole.Admin, UserRole.Receptionist, UserRole.Student, UserRole.KitchenStaff];
  readonly statusOptions = [UserStatus.Active, UserStatus.PendingActivation, UserStatus.Disabled];

  displayedColumns: string[] = [
    'name',
    'email',
    'role',
    'status',
    'createdAtUtc',
    'actions'
  ];

  constructor() {
    super();
    this.request = new ListUsersRequest();
    this.request.paging.pageSize = 10;
    // Same as the backend default; the table header shows the arrow on "Name"
    this.request.sortBy = 'name';
    this.request.sortDescending = false;
  }

  ngOnInit(): void {
    // The search field reloads 400 ms after the user stops typing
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
        this.stopLoading(this.translate.instant('USERS.ERROR_LOAD'));
        console.error('Load users error:', err);
      }
    });
  }

  /** The admin cannot delete their own account (the backend checks it too). */
  isMe(user: ListUsersQueryDto): boolean {
    return user.id === this.currentUser.snapshot?.userId;
  }

  fullName(user: ListUsersQueryDto): string {
    return `${user.firstname} ${user.lastname}`.trim();
  }

  // Table rows are untyped in the template, so the lookups go through typed methods
  roleKey(user: ListUsersQueryDto): string {
    return user.role ? USER_ROLE_KEYS[user.role] : 'USERS.NO_ROLE';
  }

  statusKey(user: ListUsersQueryDto): string {
    return USER_STATUS_KEYS[user.status];
  }

  // === Filters ===

  get hasFilters(): boolean {
    const r = this.request;
    return !!r.search || r.role != null || r.status != null;
  }

  /** Any filter changed -> start again from page 1. */
  onFilterChange(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onClearFilters(): void {
    this.request.search = null;
    this.request.role = null;
    this.request.status = null;
    this.onFilterChange();
  }

  // === UI Actions ===

  onCreate(): void {
    this.router.navigate(['/admin/users/add']);
  }

  onEdit(user: ListUsersQueryDto): void {
    this.router.navigate(['/admin/users', user.id, 'edit']);
  }

  onResendActivation(user: ListUsersQueryDto): void {
    this.dialogHelper
      .confirm('USERS.DIALOGS.RESEND_TITLE', 'USERS.DIALOGS.RESEND_MESSAGE', { email: user.email }, 'forward_to_inbox')
      .subscribe(result => {
        if (result && result.button === DialogButton.YES) {
          this.performResend(user);
        }
      });
  }

  private performResend(user: ListUsersQueryDto): void {
    this.startLoading();

    this.api.resendActivation(user.id).subscribe({
      next: () => {
        this.stopLoading();
        this.toaster.success(this.translate.instant('USERS.DIALOGS.SUCCESS_RESEND', { email: user.email }));
      },
      error: (err) => {
        this.stopLoading();
        this.dialogHelper.showError('DIALOGS.TITLES.ERROR', 'USERS.DIALOGS.ERROR_RESEND').subscribe();
        console.error('Resend activation error:', err);
      }
    });
  }

  onDelete(user: ListUsersQueryDto): void {
    const name = this.fullName(user) || user.email;
    this.dialogHelper.confirmDelete(name, 'USERS.DIALOGS.DELETE_MESSAGE').subscribe(result => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDelete(user);
      }
    });
  }

  private performDelete(user: ListUsersQueryDto): void {
    this.startLoading();

    this.api.delete(user.id).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('USERS.DIALOGS.SUCCESS_DELETE'));
        // If the last user on the page was deleted, go one page back
        if (this.items.length === 1 && this.paging.page > 1) {
          this.paging.page--;
        }
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();
        // The student lives in a room -> say why, not just "error"
        const messageKey = err.error?.code === 'users.has_contract'
          ? 'USERS.DIALOGS.ERROR_DELETE_HAS_CONTRACT'
          : 'USERS.DIALOGS.ERROR_DELETE';
        this.dialogHelper.showError('DIALOGS.TITLES.ERROR', messageKey).subscribe();
        console.error('Delete user error:', err);
      }
    });
  }
}
