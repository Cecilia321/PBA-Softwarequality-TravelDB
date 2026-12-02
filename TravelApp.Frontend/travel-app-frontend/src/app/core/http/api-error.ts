import { HttpErrorResponse } from '@angular/common/http';

export function apiError(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) {
    return 'Der opstod en fejl. Prøv igen.';
  }
  if (error.status === 0) {
    return 'Der kunne ikke oprettes forbindelse til serveren.';
  }
  if (error.status >= 500) {
    return 'Der opstod en fejl på serveren.';
  }
  const body: unknown = error.error;
  if (typeof body === 'object' && body !== null && 'error' in body &&
      typeof body.error === 'string' && body.error.trim()) {
    return body.error;
  }
  if (error.status === 401) {
    return 'Du skal være logget ind.';
  }
  if (error.status === 403) {
    return 'Du har ikke adgang til denne handling.';
  }
  return 'Der opstod en fejl. Prøv igen.';
}
