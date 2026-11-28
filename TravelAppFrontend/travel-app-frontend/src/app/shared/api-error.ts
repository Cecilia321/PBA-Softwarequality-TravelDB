import { HttpErrorResponse } from '@angular/common/http';

export function apiError(error: HttpErrorResponse): string {
  if (error.status === 0) {
    return 'Der kunne ikke oprettes forbindelse til serveren.';
  }

  if (error.status === 401) {
    return error.error?.error ?? 'Du skal være logget ind.';
  }

  if (error.status >= 500) {
    return 'Der opstod en fejl på serveren.';
  }

  return error.error?.error
    ?? error.error?.title
    ?? 'Der opstod en fejl. Prøv igen.';
}