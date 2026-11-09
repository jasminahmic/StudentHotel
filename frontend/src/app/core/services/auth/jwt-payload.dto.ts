// JWT payload as it comes from the token
export interface JwtPayloadDto {
  sub: string;
  email: string;
  is_admin: string;
  is_receptionist: string;
  is_student: string;
  is_kitchen_staff: string;
  ver: string;
  iat: number;
  exp: number;
  aud: string;
  iss: string;
}
