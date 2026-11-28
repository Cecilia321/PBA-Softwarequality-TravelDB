import {
  Component,
  OnInit,
  inject,
  signal
} from '@angular/core';

import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';

import {
  TripsService,
  LocationsService,
  GetTripsResponse,
  GetCountriesResponse,
  GetContinentsResponse
} from '../../api';

import { apiError } from '../../shared/api-error';
import { tripDuration } from '../../shared/trip-duration';
import { tripStatusClass, tripStatusLabel } from '../../shared/trip-status-display-helper';

@Component({
  selector: 'app-trips',
  standalone: true,
  imports: [FormsModule, DatePipe, RouterLink],
  templateUrl: './trips.component.html'
})
export class TripsComponent implements OnInit {
  private tripsApi = inject(TripsService);
  private locations = inject(LocationsService);

  trips = signal<GetTripsResponse[]>([]);
  countries = signal<GetCountriesResponse[]>([]);
  continents = signal<GetContinentsResponse[]>([]);

  countryId: number | null = null;
  continentId: number | null = null;

  pageNumber = signal(1);
  totalPages = signal(1);

  error = signal('');

  duration = tripDuration;
  statusLabel = tripStatusLabel;
  statusClass = tripStatusClass;

  ngOnInit() {
    this.locations.apiLocationsContinentsGet().subscribe({
      next: result => this.continents.set(result),
      error: err => this.error.set(apiError(err))
    });

    this.loadCountries();
    this.loadTrips();
  }

  loadCountries() {
    this.locations.apiLocationsCountriesGet({
      continentId: this.continentId ?? undefined
    }).subscribe({
      next: result => this.countries.set(result),
      error: err => this.error.set(apiError(err))
    });
  }

  loadTrips() {
    this.error.set('');

    this.tripsApi.apiTripsMineGet({
      countryId: this.countryId ?? undefined,
      continentId: this.continentId ?? undefined,
      pageNumber: this.pageNumber()
    }).subscribe({
      next: result => {
        this.trips.set(result.items ?? []);

        const totalCount = Number(result.totalCount ?? 0);
        const pageSize = Number(result.pageSize ?? 10) || 10;

        this.totalPages.set(
          Math.max(1, Math.ceil(totalCount / pageSize))
        );
      },

      error: err => this.error.set(apiError(err))
    });
  }

  changeContinent() {
    this.countryId = null;
    this.loadCountries();
    this.applyFilters();
  }

  applyFilters() {
    this.pageNumber.set(1);
    this.loadTrips();
  }

  changePage(page: number) {
    this.pageNumber.set(page);
    this.loadTrips();
  }
}