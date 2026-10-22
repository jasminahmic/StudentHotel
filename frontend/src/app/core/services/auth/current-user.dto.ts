export interface CurrentUserDto {
  userId: number;
  email: string;
  isAdmin: boolean;
  isReceptionist: boolean;
  isStudent: boolean;
  isKitchenStaff: boolean;
  tokenVersion: number;
}
