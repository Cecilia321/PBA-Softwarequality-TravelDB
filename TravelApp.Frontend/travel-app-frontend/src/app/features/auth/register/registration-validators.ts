import { AbstractControl, ValidationErrors } from '@angular/forms';

export function usernameValidator(control: AbstractControl): ValidationErrors | null {
  const value: unknown = control.value;
  if (typeof value !== 'string' || value.length < 4 || value.length > 30 ||
      /[^\p{L}0-9_]/u.test(value) || /[\uD800-\uDFFF]/.test(value)) {
    return { username: true };
  }
  return null;
}

export function passwordValidator(control: AbstractControl): ValidationErrors | null {
  const value: unknown = control.value;
  if (typeof value !== 'string' || value.length < 4 || value.length > 30) {
    return { password: true };
  }
  return null;
}
