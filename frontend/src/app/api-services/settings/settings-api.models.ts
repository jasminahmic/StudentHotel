/**
 * AppSettingsEntity.Constraints (same limits as the backend validator)
 */
export const SETTINGS_CONSTRAINTS = {
  monthlyPriceMin: 0.01,
  monthlyPriceMax: 5000,
  dueDayMin: 1,
  dueDayMax: 28,
};

/**
 * Response for GET /Settings
 * Corresponds to: GetAppSettingsQueryDto.cs
 */
export interface GetAppSettingsQueryDto {
  monthlyPrice: number;
  dueDay: number;
  modifiedAtUtc?: string | null;
}

/**
 * Body for PUT /Settings (admin)
 * Corresponds to: UpdateAppSettingsCommand.cs
 */
export interface UpdateAppSettingsCommand {
  monthlyPrice: number;
  dueDay: number;
}
