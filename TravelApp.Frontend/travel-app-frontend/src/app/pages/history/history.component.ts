import {
  Component,
  OnInit,
  inject,
  signal
} from '@angular/core';

import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';

import {
  TripsService,
  UsersService,
  GetTripsResponse,
  GetTripsCityResponse,
  GetVisitedCountriesResponse,
  TripStatus
} from '../../api';

import { AuthService } from '../../services/auth.service';
import { apiError } from '../../shared/api-error';
import { tripDuration } from '../../shared/trip-duration';

@Component({
  selector: 'app-history',
  standalone: true,
  imports: [DatePipe, RouterLink],
  templateUrl: './history.component.html'
})
export class HistoryComponent implements OnInit {
  private tripsApi = inject(TripsService);
  private users = inject(UsersService);
  private auth = inject(AuthService);

  trips = signal<GetTripsResponse[]>([]);
  cities = signal<GetTripsCityResponse[]>([]);
  countries = signal<GetVisitedCountriesResponse[]>([]);

  loading = signal(true);
  error = signal('');

  duration = tripDuration;

  async ngOnInit() {
    const userId = Number(this.auth.currentUser()?.userId);

    if (!Number.isInteger(userId) || userId <= 0) {
      this.error.set('Du skal være logget ind.');
      this.loading.set(false);

      return;
    }

    try {
      const firstPage = await firstValueFrom(
        this.tripsApi.apiTripsMineGet({
          pageNumber: 1
        })
      );

      const allTrips = [...(firstPage.items ?? [])];

      const totalCount = Number(firstPage.totalCount ?? 0);
      const pageSize = Number(firstPage.pageSize ?? 10) || 10;

      const totalPages = Math.ceil(totalCount / pageSize);

      for (let page = 2; page <= totalPages; page++) {
        const result = await firstValueFrom(
          this.tripsApi.apiTripsMineGet({
            pageNumber: page
          })
        );

        allTrips.push(...(result.items ?? []));
      }

      const completedTrips = allTrips.filter(
        trip => trip.status === TripStatus.Completed
      );

      this.trips.set(completedTrips);

      const uniqueCities = new Map<number, GetTripsCityResponse>();

      for (const trip of completedTrips) {
        for (const city of trip.cities ?? []) {
          const cityId = Number(city.id);

          if (Number.isInteger(cityId) && cityId > 0) {
            uniqueCities.set(cityId, city);
          }
        }
      }

      this.cities.set(
        Array.from(uniqueCities.values())
          .sort((a, b) =>
            (a.name ?? '').localeCompare(b.name ?? '')
          )
      );

      const countries = await firstValueFrom(
        this.users.apiUsersUserIdVisitedCountriesGet({
          userId: userId
        })
      );

      this.countries.set(countries);

    } catch (error) {
      this.error.set(apiError(error as HttpErrorResponse));
    } finally {
      this.loading.set(false);
    }
  }
}