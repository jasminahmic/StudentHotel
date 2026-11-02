// === COMMANDS (WRITE) ===

/**
 * Command for POST /Auth/login
 * Corresponds to: LoginCommand.cs
 */
export interface LoginCommand {
  email: string;
  password: string;
  fingerprint?: string | null;
}

/**
 * Response for POST /Auth/login
 * Corresponds to: LoginCommandDto.cs
 */
export interface LoginCommandDto {
  accessToken: string;
  refreshToken: string;
  /**
   * ISO string (UTC) returned by backend
   * Example: "2025-12-02T23:59:59Z"
   */
  expiresAtUtc: string;
}

/**
 * Command for POST /Auth/refresh
 * Corresponds to: RefreshTokenCommand.cs
 */
export interface RefreshTokenCommand {
  refreshToken: string;
  fingerprint?: string | null;
}

/**
 * Response for POST /Auth/refresh
 * Corresponds to: RefreshTokenCommandDto.cs
 */
export interface RefreshTokenCommandDto {
  accessToken: string;
  refreshToken: string;
  /**
   * ISO string (UTC) when access token expires
   */
  accessTokenExpiresAtUtc: string;
  /**
   * ISO string (UTC) when refresh token expires
   */
  refreshTokenExpiresAtUtc: string;
}

/**
 * Command for POST /Auth/logout
 * Corresponds to: LogoutCommand.cs
 */
export interface LogoutCommand {
  refreshToken: string;
}

/**
 * Command for POST /Auth/activate
 * Corresponds to: ActivateAccountCommand.cs
 */
export interface ActivateAccountCommand {
  token: string;
  password: string;
}

/**
 * Password rules: same as StudentHotelUserEntity.Constraints
 * (used on activation and on "change password").
 */
export const PASSWORD_RULES = {
  minLength: 8,
  maxLength: 100,
  pattern: /^(?=.*[A-Za-z])(?=.*\d).+$/, // at least one letter and one digit
};

/**
 * Command for POST /Auth/change-password (any logged-in user)
 * Corresponds to: ChangePasswordCommand.cs
 */
export interface ChangePasswordCommand {
  currentPassword: string;
  newPassword: string;
  /** This browser's refresh token: it stays valid, other devices are logged out. */
  refreshToken?: string | null;
}

// === QUERIES (READ) ===

/**
 * Response for GET /Auth/activation-info?token=...
 * Corresponds to: GetActivationInfoQueryDto.cs
 */
export interface GetActivationInfoQueryDto {
  firstname: string;
  email: string;
}
