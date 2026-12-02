export function validateTripDates(startDate: string, endDate: string, earliestStartDate?: string): string | null {
  if (earliestStartDate && startDate && startDate < earliestStartDate) {
    return 'Startdato må ikke ligge før dags dato.';
  }
  if (startDate && endDate && endDate <= startDate) {
    return 'Slutdato skal være mindst en dag efter startdato.';
  }
  return null;
}

// The API compares calendar dates to DateTime.UtcNow, not browser-local midnight.
export function utcCalendarDate(date = new Date()): string {
  return date.toISOString().slice(0, 10);
}
