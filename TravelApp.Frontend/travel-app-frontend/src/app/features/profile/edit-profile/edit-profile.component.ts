import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize } from 'rxjs';
import { ExternalCitySearchComponent } from '../../../shared/external-city-search/external-city-search.component';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import {
  UsersService,
  ExternalCityDTO
} from '../../../api';

import { AuthService } from '../../../core/auth/auth.service';
import { apiError } from '../../../core/http/api-error';

@Component({
  selector: 'app-edit-profile',
  standalone: true,
  imports: [FormsModule, RouterLink, ExternalCitySearchComponent],
  templateUrl: './edit-profile.component.html'
})
export class EditProfileComponent {
  private readonly users = inject(UsersService);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  firstName = '';
  lastName = '';

  private readonly destroyRef = inject(DestroyRef);
  readonly saving = signal(false);

  error = signal('');
  message = signal('');

  saveProfile() {
    const userId = this.auth.currentUser()?.userId;

    if (!userId || this.saving()) {
      return;
    }

    this.error.set('');

    this.saving.set(true);
    this.users.apiUsersUserIdPut({
      userId,
      updateUserRequest: {
        firstName: this.firstName.trim() || undefined,
        lastName: this.lastName.trim() || undefined
      }
    }).pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.saving.set(false))).subscribe({
      next: () => this.router.navigate(['/profile']),
      error: err => this.error.set(apiError(err))
    });
  }

  setHomeCity(city: ExternalCityDTO) {
    const externalCityId = city.externalCityId;
    const userId = this.auth.currentUser()?.userId;

    if (!userId || !externalCityId || this.saving()) {
      return;
    }

    this.error.set('');
    this.message.set('');

    this.saving.set(true);
    this.users.apiUsersUserIdHomeCityPut({
      userId,
      setHomeCityRequest: {
        externalCityId
      }
    }).pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.saving.set(false))).subscribe({
      next: () => {
        this.message.set('Din hjemby er blevet opdateret.');

      },
      error: err => this.error.set(apiError(err))
    });
  }

  deleteProfile() {
    const userId = this.auth.currentUser()?.userId;

    if (!userId || this.saving()) {
      return;
    }

    const confirmed = confirm(
      'Vil du slette din profil og alle dine rejser?'
    );

    if (!confirmed) {
      return;
    }

    this.saving.set(true);
    this.users.apiUsersUserIdDelete({ userId }).pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.saving.set(false))).subscribe({
      next: () => {
        this.auth.clearSession();
        this.auth.logout().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
          next: () => this.router.navigate(['/']),
          error: err => {
            this.error.set(
              'Profilen er slettet, men logout mislykkedes. ' +
              apiError(err)
            );
          }
        });
      },
      error: err => this.error.set(apiError(err))
    });
  }
}