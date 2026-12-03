import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Observable, expand, map, reduce, EMPTY } from 'rxjs';
import { TripsService, UsersService, GetTripsResponse, GetVisitedCitiesResponse, GetVisitedCountriesResponse, TripStatus } from '../../../api';
import { AuthService } from '../../../core/auth/auth.service';
import { apiError } from '../../../core/http/api-error';
import { LoadState } from '../../../shared/load-state';
import { TripCardComponent } from '../trip-card/trip-card.component';

@Component({
  selector: 'app-history',
  imports: [RouterLink, TripCardComponent],
  templateUrl: './history.component.html'
})
export class HistoryComponent implements OnInit {
  private readonly tripsApi = inject(TripsService);
  private readonly users = inject(UsersService);
  private readonly auth = inject(AuthService);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly trips = signal<LoadState<GetTripsResponse[]>>({ status: 'loading' });
  protected readonly cities = signal<LoadState<GetVisitedCitiesResponse[]>>({ status: 'loading' });
  protected readonly countries = signal<LoadState<GetVisitedCountriesResponse[]>>({ status: 'loading' });
  protected readonly error = signal('');

  ngOnInit(): void {
    const userId = this.auth.currentUser()?.userId;
    if (!userId) {
      this.error.set('Du skal være logget ind.');
      return;
    }
    this.users.apiUsersUserIdVisitedCitiesGet({ userId }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: data => this.cities.set({ status: 'success', data }),
      error: error => this.cities.set({ status: 'error', message: apiError(error) })
    });
    this.users.apiUsersUserIdVisitedCountriesGet({ userId }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: data => this.countries.set({ status: 'success', data }),
      error: error => this.countries.set({ status: 'error', message: apiError(error) })
    });
    this.loadCompletedTrips().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: data => this.trips.set({ status: 'success', data }),
      error: error => this.trips.set({ status: 'error', message: apiError(error) })
    });
  }

  private loadCompletedTrips(): Observable<GetTripsResponse[]> {
    return this.tripsApi.apiTripsMineGet({ pageNumber: 1 }).pipe(
      map(result => ({ result, page: 1 })),
      expand(({ result, page }) => page < Math.ceil((result.totalCount ?? 0) / (result.pageSize || 10))
        ? this.tripsApi.apiTripsMineGet({ pageNumber: page + 1 }).pipe(map(next => ({ result: next, page: page + 1 })))
        : EMPTY),
      reduce((trips, { result }) => [...trips, ...(result.items ?? []).filter(trip => trip.status === TripStatus.Completed)], [] as GetTripsResponse[])
    );
  }
}
