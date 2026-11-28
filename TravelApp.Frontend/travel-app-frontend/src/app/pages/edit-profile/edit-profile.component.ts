import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import {
  UsersService,
  ExternalLocationsService,
  ExternalCityDTO
} from '../../api';

import { AuthService } from '../../services/auth.service';
import { apiError } from '../../shared/api-error';

@Component({
  selector: 'app-edit-profile',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './edit-profile.component.html'
})
export class EditProfileComponent {
  private users = inject(UsersService);
  private external = inject(ExternalLocationsService);
  private auth = inject(AuthService);
  private router = inject(Router);

  firstName = '';
  lastName = '';

  cityName = '';
  countryCode = '';

  cities = signal<ExternalCityDTO[]>([]);

  error = signal('');
  message = signal('');

  saveProfile() {
    const userId = this.auth.currentUser()?.userId;

    if (!userId) {
      return;
    }

    this.error.set('');

    this.users.apiUsersUserIdPut({
      userId,
      updateUserRequest: {
        firstName: this.firstName.trim() || undefined,
        lastName: this.lastName.trim() || undefined
      }
    }).subscribe({
      next: () => this.router.navigate(['/profile']),
      error: err => this.error.set(apiError(err))
    });
  }

  searchCities() {
    this.error.set('');
    this.message.set('');

    this.external.apiExternalLocationsCitiesGet({
      cityName: this.cityName.trim() || undefined,
      countryCode: this.countryCode.trim() || undefined
    }).subscribe({
      next: result => this.cities.set(result),
      error: err => this.error.set(apiError(err))
    });
  }

  setHomeCity(externalCityId: number | undefined) {
    const userId = this.auth.currentUser()?.userId;

    if (!userId || !externalCityId) {
      return;
    }

    this.error.set('');
    this.message.set('');

    this.users.apiUsersUserIdHomeCityPut({
      userId,
      setHomeCityRequest: {
        externalCityId
      }
    }).subscribe({
      next: () => {
        this.message.set('Din hjemby er blevet opdateret.');
        this.cities.set([]);
      },
      error: err => this.error.set(apiError(err))
    });
  }

  deleteProfile() {
    const userId = this.auth.currentUser()?.userId;

    if (!userId) {
      return;
    }

    const confirmed = confirm(
      'Vil du slette din profil og alle dine rejser?'
    );

    if (!confirmed) {
      return;
    }

    this.users.apiUsersUserIdDelete({ userId }).subscribe({
      next: () => {
        this.auth.logout().subscribe({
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