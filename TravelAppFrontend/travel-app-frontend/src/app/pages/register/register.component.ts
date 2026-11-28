import {
  Component,
  OnInit,
  inject,
  signal
} from '@angular/core';

import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import {
  AuthService,
  LocationsService,
  RegisterRequest,
  GetCountriesResponse,
  GetCitiesResponse
} from '../../api';

import { apiError } from '../../shared/api-error';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './register.component.html'
})
export class RegisterComponent implements OnInit {
  private auth = inject(AuthService);
  private locations = inject(LocationsService);
  private router = inject(Router);

  countries = signal<GetCountriesResponse[]>([]);
  cities = signal<GetCitiesResponse[]>([]);

  countryId: number | null = null;

  request: RegisterRequest = {
    userName: '',
    password: '',
    firstName: '',
    lastName: '',
    birthday: '',
    cityId: 0
  };

  error = signal('');

  ngOnInit() {
    this.locations.apiLocationsCountriesGet({}).subscribe({
      next: result => this.countries.set(result),
      error: err => this.error.set(apiError(err))
    });
  }

  loadCities() {
    this.request.cityId = 0;
    this.cities.set([]);

    if (this.countryId === null) {
      return;
    }

    this.locations.apiLocationsCitiesGet({
      countryId: this.countryId
    }).subscribe({
      next: result => this.cities.set(result),
      error: err => this.error.set(apiError(err))
    });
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