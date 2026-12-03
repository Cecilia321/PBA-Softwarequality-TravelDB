import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { BASE_PATH } from '../../../api';
import { AuthService } from '../../../core/auth/auth.service';
import { LoginComponent } from './login.component';

describe('LoginComponent – P8, FR-02/03, PD16', () => {
  beforeEach(() => { TestBed.configureTestingModule({
    imports: [LoginComponent],
    providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting(), { provide: BASE_PATH, useValue: '' }]
  }); });
  afterEach(() => TestBed.inject(HttpTestingController).verify());

  async function fillLogin() {
    const fixture = TestBed.createComponent(LoginComponent);
    fixture.detectChanges();
    await fixture.whenStable();
    const element = fixture.nativeElement as HTMLElement;
    for (const [id, value] of [['username', 'Travel_123'], ['password', 'pass123']]) {
      const input = element.querySelector<HTMLInputElement>(`#${id}`)!;
      input.value = value;
      input.dispatchEvent(new Event('input'));
    }
    fixture.detectChanges();
    return { fixture, element, button: element.querySelector<HTMLButtonElement>('button[type="submit"]')! };
  }

  it('P8-T02/T03: displays failed login without navigation and allows retry', async () => {
    // Arrange
    const { fixture, element, button } = await fillLogin();
    const router = TestBed.inject(Router);
    const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    // Act
    button.click();
    fixture.detectChanges();
    const http = TestBed.inject(HttpTestingController);
    const request = http.expectOne({ method: 'POST', url: '/api/auth/login' });
    expect(button.disabled).toBe(true);
    request.flush({ error: 'Ugyldigt brugernavn eller adgangskode.' }, { status: 401, statusText: 'Unauthorized' });
    fixture.detectChanges();
    // Assert
    expect(element.querySelector('[role="alert"]')?.textContent).toContain('Ugyldigt brugernavn eller adgangskode.');
    expect(navigate).not.toHaveBeenCalled();
    expect(button.disabled).toBe(false);
  });

  it('P8-T01: updates session and navigates after a successful login', async () => {
    const { button } = await fillLogin();
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    button.click();
    const request = TestBed.inject(HttpTestingController).expectOne({ method: 'POST', url: '/api/auth/login' });
    expect(request.request.body).toEqual({ userName: 'Travel_123', password: 'pass123' });
    request.flush({ userId: 7, userName: 'Travel_123' });
    expect(TestBed.inject(AuthService).currentUser()?.userId).toBe(7);
    expect(navigate).toHaveBeenCalledWith(['/profile']);
  });
});
