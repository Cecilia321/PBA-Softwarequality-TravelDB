import { FormControl } from '@angular/forms';
import { describe, expect, it } from 'vitest';
import { passwordValidator, usernameValidator } from './registration-validators';

describe('Registration input validation – P1–P4, FR-05/06, PD6', () => {
  it.each([3, 4, 5, 29, 30, 31])('P1: username length %i', length => {
    // Arrange
    const control = new FormControl('a'.repeat(length));
    // Act
    const result = usernameValidator(control);
    // Assert
    expect(result === null).toBe(length >= 4 && length <= 30);
  });

  it.each(['Travel', 'ÆØÅæøå', '123456', '____', 'Travel_123'])('P2: accepts %s', username => {
    expect(usernameValidator(new FormControl(username))).toBeNull();
  });

  it.each(['Travel!', 'Travel 123', 'Travel@123', '🌍🌍🌍🌍', '    ', 'Travel\n', '', null])('P2: rejects %s', username => {
    expect(usernameValidator(new FormControl(username))).toEqual({ username: true });
  });

  it.each([3, 4, 5, 29, 30, 31])('P3: password length %i', length => {
    expect(passwordValidator(new FormControl('a'.repeat(length))) === null).toBe(length >= 4 && length <= 30);
  });

  // The actual API permits every character, including a password consisting solely of spaces.
  it.each(['ÆØÅæøå', '!@#$%&_-🌍', 'Travel  App', '    '])('P4: accepts %s without trimming', password => {
    expect(passwordValidator(new FormControl(password))).toBeNull();
  });
  it.each(['', null])('P3: rejects missing password %s', password => {
    expect(passwordValidator(new FormControl(password))).toEqual({ password: true });
  });
});
