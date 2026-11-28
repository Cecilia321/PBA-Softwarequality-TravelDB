import {
  Component,
  OnInit,
  inject,
  signal
} from '@angular/core';

import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';

import {
  LocationsService,
  GetCitiesResponse,
  GetCountriesResponse,
  GetContinentsResponse
} from '../../api';

import { apiError } from '../../shared/api-error';

@Component({
  selector: 'app-destinations',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './destinations.component.html'
})
export class DestinationsComponent implements OnInit {
  private locations = inject(LocationsService);

  cities = signal<GetCitiesResponse[]>([]);
  countries = signal<GetCountriesResponse[]>([]);
  allCountries = signal<GetCountriesResponse[]>([]);
  continents = signal<GetContinentsResponse[]>([]);

  continentId: number | null = null;
  countryId: number | null = null;

  search = '';
  descending = false;

  error = signal('');

  ngOnInit() {
    forkJoin({
      countries: this.locations.apiLocationsCountriesGet({}),
      continents: this.locations.apiLocationsContinentsGet()
    }).subscribe({
      next: result => {
        this.countries.set(result.countries);
        this.allCountries.set(result.countries);
        this.continents.set(result.continents);

        this.loadCities();
      },

      error: err => this.error.set(apiError(err))
    });
  }

  changeContinent() {
    this.countryId = null;

    this.locations.apiLocationsCountriesGet({
      continentId: this.continentId ?? undefined
    }).subscribe({
      next: result => {
        this.countries.set(result);
        this.loadCities();
      },

      error: err => this.error.set(apiError(err))
    });
  }

  loadCities() {
    this.error.set('');

    this.locations.apiLocationsCitiesGet({
      countryId: this.countryId ?? undefined,
      search: this.search.trim() || undefined,
      descending: this.descending
    }).subscribe({
      next: result => {
        if (this.continentId !== null) {
          const countryIds = new Set(
            this.countries().map(country => Number(country.id))
          );

          result = result.filter(
            city => countryIds.has(Number(city.countryId))
          );
        }

        this.cities.set(result);
      },

      error: err => this.error.set(apiError(err))
    });
  }

  getCountryName(countryId: number | undefined | null): string {
    return this.allCountries().find(
      country => Number(country.id) === Number(countryId)
    )?.name ?? '';
  }
}