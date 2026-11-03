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

/**
 * Response for GET /Dashboard/charts?months=6 (story #16)
 * Corresponds to: GetDashboardChartsQueryDto.cs
 */
export interface DashboardChartsDto {
  today: string;
  /** Oldest month first; the last one is the current month. */
  months: ChartMonthDto[];
  totalBedsNow: number;
  paymentMethods: ChartPaymentMethodsDto;
  /** Active rooms by floor, lowest first. */
  floors: ChartFloorDto[];
}

export interface ChartMonthDto {
  year: number;
  month: number;
  paidAmount: number;
  unpaidAmount: number;
  /** Students living here on the last day of the month (today for the current month). */
  residents: number;
}

export interface ChartPaymentMethodsDto {
  stripeCount: number;
  stripeAmount: number;
  cashCount: number;
  cashAmount: number;
}

export interface ChartFloorDto {
  floor: number;
  totalBeds: number;
  occupiedBeds: number;
}

export interface DashboardMoveOutDto {
  contractId: number;
  studentName: string;
  roomId: number;
  roomNumber: string;
  plannedEndDate: string;
}
