// payload kako dolazi iz JWT-a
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
