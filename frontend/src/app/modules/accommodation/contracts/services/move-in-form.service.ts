import { Injectable, inject } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import { formatDate } from '@angular/common';

/**
 * Same limits as ContractEntity.Constraints on the backend.
 */
export const CONTRACT_CONSTRAINTS = {
  startDateMaxDaysInPast: 30,
  startDateMaxDaysInFuture: 180,
  maxDurationMonths: 12,
  noteMaxLength: 500,
  endDateMaxDaysInPast: 30,
};

/** The student field holds the text while typing, and the student object once one is picked. */
function studentSelectedValidator(control: AbstractControl): ValidationErrors | null {
  const v = control.value;
  if (!v) return null; // "required" handles an empty field
  return typeof v === 'object' ? null : { studentNotSelected: true };
}

/**
 * Creates the move-in form and turns validation errors into translation keys.
 * Date limits are set on the datepickers ([min]/[max]), which add the
 * matDatepickerMin / matDatepickerMax errors handled below.
 */
@Injectable()
export class MoveInFormService {
  private fb = inject(FormBuilder);

  createForm(): FormGroup {
    const today = MoveInFormService.today();

    return this.fb.group({
      student: [null, [Validators.required, studentSelectedValidator]],
      roomId: [null, [Validators.required]],
      startDate: [today, [Validators.required]],
      plannedEndDate: [MoveInFormService.endOfAcademicYear(today), [Validators.required]],
      note: ['', [Validators.maxLength(CONTRACT_CONSTRAINTS.noteMaxLength)]]
    });
  }

  /** Today at midnight (the datepicker works with dates without time). */
  static today(): Date {
    const d = new Date();
    return new Date(d.getFullYear(), d.getMonth(), d.getDate());
  }

  static addDays(date: Date, days: number): Date {
    return new Date(date.getFullYear(), date.getMonth(), date.getDate() + days);
  }

  static addMonths(date: Date, months: number): Date {
    return new Date(date.getFullYear(), date.getMonth() + months, date.getDate());
  }

  /** The next 30 June after the given date (the academic year ends in June). */
  static endOfAcademicYear(date: Date): Date {
    let end = new Date(date.getFullYear(), 5, 30);
    if (end <= date) {
      end = new Date(date.getFullYear() + 1, 5, 30);
    }
    return end;
  }

  /** 'yyyy-MM-dd' from the backend -> local Date (new Date('yyyy-MM-dd') would read it as UTC). */
  static fromDateOnly(value: string): Date {
    const [y, m, d] = value.split('-').map(Number);
    return new Date(y, m - 1, d);
  }

  /**
   * Date -> 'yyyy-MM-dd' for the backend (DateOnly).
   * Not toISOString(): that converts to UTC and can move the date one day back.
   */
  static toDateOnly(date: Date): string {
    const mm = String(date.getMonth() + 1).padStart(2, '0');
    const dd = String(date.getDate()).padStart(2, '0');
    return `${date.getFullYear()}-${mm}-${dd}`;
  }

  /**
   * Returns { key, params } for the translate pipe, or null when the control is fine.
   */
  getError(form: FormGroup, controlName: string): { key: string; params?: any } | null {
    const control = form.get(controlName);
    if (!control || !control.errors || !control.touched) {
      return null;
    }

    const e = control.errors;
    const format = (d: Date) => formatDate(d, 'dd.MM.yyyy', 'en-US');

    if (e['matDatepickerParse']) return { key: 'VALIDATION.DATE' };
    if (e['required']) return { key: 'VALIDATION.REQUIRED' };
    if (e['maxlength']) return { key: 'VALIDATION.MAX_LENGTH', params: { max: e['maxlength'].requiredLength } };
    if (e['studentNotSelected']) return { key: 'CONTRACTS.MOVE_IN_FORM.STUDENT_NOT_SELECTED' };
    if (e['matDatepickerMin']) return { key: 'CONTRACTS.MOVE_IN_FORM.DATE_MIN', params: { date: format(e['matDatepickerMin'].min) } };
    if (e['matDatepickerMax']) return { key: 'CONTRACTS.MOVE_IN_FORM.DATE_MAX', params: { date: format(e['matDatepickerMax'].max) } };

    return { key: 'VALIDATION.CUSTOM' };
  }
}
