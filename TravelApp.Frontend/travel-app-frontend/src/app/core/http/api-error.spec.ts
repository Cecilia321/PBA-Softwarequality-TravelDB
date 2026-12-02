import { HttpErrorResponse } from '@angular/common/http';
import { describe, expect, it } from 'vitest';
import { apiError } from './api-error';

describe('API error presentation – PD8, PD16', () => {
  it('shows an expected API validation error', () => {
    const response = new HttpErrorResponse({ status: 400, error: { error: 'Ugyldige datoer.' } });
    expect(apiError(response)).toBe('Ugyldige datoer.');
  });
  it('does not show technical server exception details', () => {
    const response = new HttpErrorResponse({ status: 500, error: { error: 'SQL connection details' } });
    expect(apiError(response)).toBe('Der opstod en fejl på serveren.');
  });
  it('shows a useful connection error', () => {
    expect(apiError(new HttpErrorResponse({ status: 0 }))).toBe('Der kunne ikke oprettes forbindelse til serveren.');
  });
});
