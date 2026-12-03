import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Subject, catchError, map, of, startWith, switchMap } from 'rxjs';
import { TripsService, LocationsService, GetCountriesResponse, GetContinentsResponse, PagedResultDTOOfGetTripsResponse } from '../../../api';
import { apiError } from '../../../core/http/api-error';
import { LoadState } from '../../../shared/load-state';
import { TripCardComponent } from '../trip-card/trip-card.component';

type TripQuery = { countryId?: number; continentId?: number; pageNumber: number };

@Component({
  selector: 'app-trips',
  imports: [FormsModule, RouterLink, TripCardComponent],
  templateUrl: './trips.component.html'
})
export class TripsComponent implements OnInit {
  private readonly tripsApi = inject(TripsService);
  private readonly locations = inject(LocationsService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly queries = new Subject<TripQuery>();
  private readonly countryQueries = new Subject<number | undefined>();
  protected readonly state = signal<LoadState<PagedResultDTOOfGetTripsResponse>>({ status: 'loading' });
  protected readonly countries = signal<GetCountriesResponse[]>([]);
  protected readonly continents = signal<GetContinentsResponse[]>([]);
  protected readonly filterError = signal('');
  protected countryId: number | null = null;
  protected continentId: number | null = null;
  protected pageNumber = 1;
  protected totalPages = 1;

  ngOnInit(): void {
    this.queries.pipe(
      switchMap(query => this.tripsApi.apiTripsMineGet(query).pipe(
        map((data): LoadState<PagedResultDTOOfGetTripsResponse> => ({ status: 'success', data })),
        catchError(error => of<LoadState<PagedResultDTOOfGetTripsResponse>>({ status: 'error', message: apiError(error) })),
        startWith<LoadState<PagedResultDTOOfGetTripsResponse>>({ status: 'loading' })
      )), takeUntilDestroyed(this.destroyRef)
    ).subscribe(state => {
      this.state.set(state);
      if (state.status === 'success') {
        this.totalPages = Math.max(1, Math.ceil((state.data.totalCount ?? 0) / (state.data.pageSize || 10)));
      }
    });
    this.countryQueries.pipe(
      switchMap(continentId => this.locations.apiLocationsCountriesGet({ continentId }).pipe(
        catchError(error => {
          this.filterError.set(apiError(error));
          return of([]);
        })
      )), takeUntilDestroyed(this.destroyRef)
    ).subscribe(countries => this.countries.set(countries));
    this.locations.apiLocationsContinentsGet().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: continents => this.continents.set(continents),
      error: error => this.filterError.set(apiError(error))
    });
    this.countryQueries.next(undefined);
    this.loadTrips();
  }

  protected loadTrips(): void {
    this.queries.next({ countryId: this.countryId ?? undefined, continentId: this.continentId ?? undefined, pageNumber: this.pageNumber });
  }

  protected changeContinent(): void {
    this.countryId = null;
    this.countries.set([]);
    this.filterError.set('');
    this.countryQueries.next(this.continentId ?? undefined);
    this.applyFilters();
  }

  protected applyFilters(): void {
    this.pageNumber = 1;
    this.loadTrips();
  }

  protected changePage(page: number): void {
    if (page >= 1 && page <= this.totalPages) {
      this.pageNumber = page;
      this.loadTrips();
    }
  }
}
