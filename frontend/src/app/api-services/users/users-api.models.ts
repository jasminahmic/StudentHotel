import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

/**
 * Corresponds to: UserRole.cs (same numbers - the API sends enums as numbers)
 */
export enum UserRole {
  Admin = 1,
  Receptionist = 2,
  Student = 3,
  KitchenStaff = 4,
}

/**
 * Corresponds to: UserStatus.cs
 */
export enum UserStatus {
  Active = 1,
  PendingActivation = 2,
  Disabled = 3,
}

/** Role -> translation key (the same keys as the role names in the menu). */
export const USER_ROLE_KEYS: Record<UserRole, string> = {
  [UserRole.Admin]: 'ROLES.ADMIN',
  [UserRole.Receptionist]: 'ROLES.RECEPTIONIST',
  [UserRole.Student]: 'ROLES.STUDENT',
  [UserRole.KitchenStaff]: 'ROLES.KITCHEN_STAFF',
};

export const USER_STATUS_KEYS: Record<UserStatus, string> = {
  [UserStatus.Active]: 'USERS.STATUS.ACTIVE',
  [UserStatus.PendingActivation]: 'USERS.STATUS.PENDING',
  [UserStatus.Disabled]: 'USERS.STATUS.DISABLED',
};

// === QUERIES (READ) ===

/**
 * Query parameters for GET /Users
 * Corresponds to: ListUsersQuery.cs
 * A filter left null is not sent, so the backend does not apply it.
 */
export class ListUsersRequest extends BasePagedQuery {
  search?: string | null;
  role?: UserRole | null;
  status?: UserStatus | null;
}

/**
 * Response item for GET /Users
 * Corresponds to: ListUsersQueryDto.cs
 */
export interface ListUsersQueryDto {
  id: number;
  firstname: string;
  lastname: string;
  email: string;
  /** null only for the template's demo users that have no role */
  role: UserRole | null;
  status: UserStatus;
  createdAtUtc: string;
}

/**
 * Response for GET /Users/{id}
 * Corresponds to: GetUserByIdQueryDto.cs
 */
export interface GetUserByIdQueryDto {
  id: number;
  firstname: string;
  lastname: string;
  email: string;
  role: UserRole | null;
  isEnabled: boolean;
  activatedAtUtc: string | null;
  createdAtUtc: string;
}

/**
 * Paged response for GET /Users
 */
export type ListUsersResponse = PageResult<ListUsersQueryDto>;

// === COMMANDS (WRITE) ===

/**
 * Command for POST /Users and PUT /Users/{id}
 * Corresponds to: CreateUserCommand.cs / UpdateUserCommand.cs (same fields)
 */
export interface UpsertUserCommand {
  firstname: string;
  lastname: string;
  email: string;
  role: UserRole;
  isEnabled: boolean;
}

/**
 * Response for POST /Users
 * Corresponds to: CreateUserCommandDto.cs
 */
export interface CreateUserCommandDto {
  id: number;
  /** false = user saved, but the activation e-mail could not be sent */
  activationEmailSent: boolean;
}
