import { describe, expect, it } from 'vitest';
import { utcCalendarDate, validateTripDates } from './trip-date-validation';

describe('Trip date feedback – P6/P7, FR-17/18, PD15', () => {
  const today = '2026-12-02';
  it.each([
    ['2026-12-01', false], ['2026-12-02', true], ['2026-12-03', true]
  ] as const)('P6: start date %s', (startDate, valid) => {
    expect(validateTripDates(startDate, '', today) === null).toBe(valid);
  });
  it.each([
    ['2026-12-01', false], ['2026-12-02', false], ['2026-12-03', true], ['2026-12-04', true]
  ] as const)('P7: end date %s', (endDate, valid) => {
    expect(validateTripDates(today, endDate, today) === null).toBe(valid);
  });
  it('accepts a calendar-day change across a month boundary', () => {
    expect(validateTripDates('2026-12-31', '2027-01-01')).toBeNull();
  });
  it('does not reject omitted dates allowed by the API', () => {
    expect(validateTripDates('', '', today)).toBeNull();
  });
  it('uses the API UTC day near local midnight', () => {
    expect(utcCalendarDate(new Date('2026-12-03T00:30:00+01:00'))).toBe('2026-12-02');
  });
});
