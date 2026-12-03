import { Component, DestroyRef, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize } from 'rxjs';
import { AuthService, ExternalCityDTO } from '../../../api';
import { apiError } from '../../../core/http/api-error';
import { ExternalCitySearchComponent } from '../../../shared/external-city-search/external-city-search.component';
import { passwordValidator, usernameValidator } from './registration-validators';

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule, RouterLink, ExternalCitySearchComponent],
  templateUrl: './register.component.html'
})
export class RegisterComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  private readonly fb = inject(NonNullableFormBuilder);
  protected readonly form = this.fb.group({
    firstName: ['', [Validators.required, Validators.maxLength(128)]],
    lastName: ['', [Validators.required, Validators.maxLength(128)]],
    birthday: ['', Validators.required],
    userName: ['', usernameValidator],
    password: ['', passwordValidator]
  });
  protected readonly selectedCity = signal<ExternalCityDTO | null>(null);
  protected readonly error = signal('');
  protected readonly saving = signal(false);

  protected selectCity(city: ExternalCityDTO): void {
    this.selectedCity.set(city);
  }

  protected register(): void {
    const externalCityId = this.selectedCity()?.externalCityId;
    if (this.saving() || this.form.invalid || !externalCityId) {
      this.form.markAllAsTouched();
      return;
    }
    this.error.set('');
    this.saving.set(true);
    this.auth.apiAuthRegisterPost({ registerRequest: { ...this.form.getRawValue(), externalCityId } }).pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.saving.set(false))
    ).subscribe({
      next: () => void this.router.navigate(['/login']),
      error: error => this.error.set(apiError(error))
    });
  }
}
