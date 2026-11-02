/**
 * Response for GET /Dashboard/reception
 * Corresponds to: GetReceptionDashboardQueryDto.cs
 * Dates are 'yyyy-MM-dd' (DateOnly on the backend).
 */
export interface ReceptionDashboardDto {
  today: string;

  activeRooms: number;
  totalBeds: number;
  occupiedBeds: number;
  freeBeds: number;
  roomsWithFreeBed: number;

  residents: number;
  studentsWithoutRoom: number;

  awayNowCount: number;
  awayNow: DashboardAwayDto[];

  upcomingMoveOutsCount: number;
  upcomingMoveOuts: DashboardMoveOutDto[];

  activeBlacklistEntries: number;

  charges: DashboardChargesDto;

  monthlyPrice?: number | null;
  dueDay?: number | null;
}

export interface DashboardChargesDto {
  year: number;
  month: number;
  paidCount: number;
  paidTotal: number;
  unpaidCount: number;
  unpaidTotal: number;
  overdueCount: number;
  /** Residents without a charge for this month yet (charges not generated). */
  residentsWithoutCharge: number;
}

export interface DashboardAwayDto {
  studentName: string;
  roomId: number;
  roomNumber: string;
  returnDate: string;
}

export interface DashboardMoveOutDto {
  contractId: number;
  studentName: string;
  roomId: number;
  roomNumber: string;
  plannedEndDate: string;
}
