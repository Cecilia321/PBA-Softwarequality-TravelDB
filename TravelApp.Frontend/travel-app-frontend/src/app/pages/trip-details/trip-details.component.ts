import {
  Component,
  OnInit,
  inject,
  signal
} from '@angular/core';

import { FormsModule } from '@angular/forms';

import {
  ActivatedRoute,
  Router,
  RouterLink
} from '@angular/router';

import {
  TripsService,
  ExternalLocationsService,
  GetTripResponse,
  ExternalCityDTO,
  TripStatus
} from '../../api';

import { apiError } from '../../shared/api-error';
import { tripDuration } from '../../shared/trip-duration';
import { tripStatusClass, tripStatusLabel } from '../../shared/trip-status-display-helper';

@Component({
  selector: 'app-trip-details',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './trip-details.component.html'
})
export class TripDetailsComponent implements OnInit {
  private trips = inject(TripsService);
  private external = inject(ExternalLocationsService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  tripId = Number(this.route.snapshot.paramMap.get('id'));

  trip = signal<GetTripResponse | null>(null);

  startDate = '';
  endDate = '';
  planNotes = '';
  experienceNotes = '';
  status: TripStatus = TripStatus.Planned;

  cityName = '';
  countryCode = '';

  searchResults = signal<ExternalCityDTO[]>([]);

  error = signal('');
  message = signal('');

  duration = tripDuration;
  statusLabel = tripStatusLabel;
  statusClass = tripStatusClass;

  ngOnInit() {
    this.loadTrip();
  }

  loadTrip() {
    this.trips.apiTripsTripIdGet({
      tripId: this.tripId
    }).subscribe({
      next: result => {
        this.trip.set(result);

        this.startDate = result.startDate?.slice(0, 10) ?? '';
        this.endDate = result.endDate?.slice(0, 10) ?? '';

        this.planNotes = result.planNotes ?? '';
        this.experienceNotes = result.experienceNotes ?? '';
        this.status = result.status ?? TripStatus.Planned;
      },
      error: err => this.error.set(apiError(err))
    });
  }

  saveTrip() {
    this.error.set('');
    this.message.set('');

    if (this.startDate && this.endDate && this.endDate <= this.startDate) {
      this.error.set(
        'Slutdato skal være mindst en dag efter startdato.'
      );

      return;
    }

    this.trips.apiTripsTripIdPut({
      tripId: this.tripId,

      updateTripRequest: {
        startDate: this.startDate || undefined,
        endDate: this.endDate || undefined,
        planNotes: this.planNotes.trim() || undefined,
        experienceNotes: this.experienceNotes.trim() || undefined,
        status: this.status
      }

    }).subscribe({
      next: () => {
        this.message.set('Rejsen er blevet opdateret.');
        this.loadTrip();
      },

      error: err => this.error.set(apiError(err))
    });
  }

  searchCities() {
    this.error.set('');

    this.external.apiExternalLocationsCitiesGet({
      cityName: this.cityName.trim() || undefined,
      countryCode: this.countryCode.trim() || undefined
    }).subscribe({
      next: result => this.searchResults.set(result),
      error: err => this.error.set(apiError(err))
    });
  }

  addCity(externalCityId: number | undefined | null) {
    const id = Number(externalCityId);

    if (!Number.isInteger(id) || id <= 0) {
      return;
    }

    if ((this.trip()?.cities?.length ?? 0) >= 100) {
      this.error.set(
        'En rejse kan maksimalt indeholde 100 destinationer.'
      );

      return;
    }

    this.error.set('');
    this.message.set('');

    this.trips.apiTripsTripIdCitiesExternalCityIdPost({
      tripId: this.tripId,
      externalCityId: id
    }).subscribe({
      next: () => {
        this.searchResults.set([]);
        this.cityName = '';
        this.message.set('Destinationen er tilføjet.');
        this.refreshDestinations();
      },

      error: err => this.error.set(apiError(err))
    });
  }

  removeCity(cityId: number | undefined | null) {
    const id = Number(cityId);

    if (!Number.isInteger(id) || id <= 0) {
      return;
    }

    this.error.set('');
    this.message.set('');

    this.trips.apiTripsTripIdCitiesCityIdDelete({
      tripId: this.tripId,
      cityId: id
    }).subscribe({
      next: () => {
        this.message.set('Destinationen er fjernet.');
        this.refreshDestinations();
      },

      error: err => this.error.set(apiError(err))
    });
  }

  refreshDestinations() {
    this.trips.apiTripsTripIdGet({
      tripId: this.tripId
    }).subscribe({
      next: result => this.trip.set(result),
      error: err => this.error.set(apiError(err))
    });
  }

  deleteTrip() {
    if (!confirm('Er du sikker på, at du vil slette rejsen?')) {
      return;
    }

    this.trips.apiTripsTripIdDelete({
      tripId: this.tripId
    }).subscribe({
      next: () => this.router.navigate(['/trips']),
      error: err => this.error.set(apiError(err))
    });
  }
}