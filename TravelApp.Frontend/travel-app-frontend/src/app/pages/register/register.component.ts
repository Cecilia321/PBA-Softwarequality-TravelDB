import {
  Component,
  inject,
  signal
} from '@angular/core';

import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import {
  AuthService,
  ExternalLocationsService,
  ExternalCityDTO,
  RegisterRequest
} from '../../api';

import { apiError } from '../../shared/api-error';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './register.component.html'
})
export class RegisterComponent {
  private auth = inject(AuthService);
  private external = inject(ExternalLocationsService);
  private router = inject(Router);

  cityName = '';
  countryCode = '';

  cities = signal<ExternalCityDTO[]>([]);
  selectedCity = signal<ExternalCityDTO | null>(null);

  request: RegisterRequest = {
    userName: '',
    password: '',
    firstName: '',
    lastName: '',
    birthday: '',
    externalCityId: 0
  };

  error = signal('');

  searchCities() {
    this.error.set('');

    this.external.apiExternalLocationsCitiesGet({
      cityName: this.cityName.trim() || undefined,
      countryCode: this.countryCode.trim() || undefined
    }).subscribe({
      next: result => this.cities.set(result),
      error: err => this.error.set(apiError(err))
    });
  }

  selectCity(city: ExternalCityDTO) {
    if (!city.externalCityId) {
      return;
    }

    this.request.externalCityId = city.externalCityId;
    this.selectedCity.set(city);
  }

  register() {
    this.error.set('');

    this.auth.apiAuthRegisterPost({
      registerRequest: this.request
    }).subscribe({
      next: () => this.router.navigate(['/login']),
      error: err => this.error.set(apiError(err))
    });
  }
}
