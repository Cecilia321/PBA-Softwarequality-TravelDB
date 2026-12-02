import { Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Subject, catchError, map, of, startWith, switchMap } from 'rxjs';
import { LocationsService, GetCitiesResponse, GetCountriesResponse, GetContinentsResponse } from '../../../api';
import { apiError } from '../../../core/http/api-error';
import { LoadState } from '../../../shared/load-state';

type CityQuery = { countryId?: number; search?: string; descending: boolean; continentId: number | null };

@Component({ selector: 'app-destinations', imports: [FormsModule, RouterLink], templateUrl: './destinations.component.html' })
export class DestinationsComponent implements OnInit {
  private readonly locations = inject(LocationsService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly queries = new Subject<CityQuery>();
  private readonly allCountries = signal<GetCountriesResponse[]>([]);
  protected readonly state = signal<LoadState<GetCitiesResponse[]>>({ status: 'loading' });
  protected readonly continents = signal<GetContinentsResponse[]>([]);
  protected readonly continentId = signal<number | null>(null);
  protected readonly countries = computed(() => this.continentId() === null
    ? this.allCountries() : this.allCountries().filter(country => country.continentId === this.continentId()));
  protected readonly countryFilterReady = signal(false);
  protected readonly filterError = signal('');
  protected countryId: number | null = null;
  protected search = '';
  protected descending = false;

  ngOnInit(): void {
    this.queries.pipe(
      switchMap(({ continentId, ...query }) => this.locations.apiLocationsCitiesGet(query).pipe(
        map((cities): LoadState<GetCitiesResponse[]> => {
          if (continentId !== null) {
            const countryIds = new Set(this.allCountries().filter(country => country.continentId === continentId).map(country => country.id));
            cities = cities.filter(city => countryIds.has(city.countryId));
          }
          return { status: 'success', data: cities };
        }),
        catchError(error => of<LoadState<GetCitiesResponse[]>>({ status: 'error', message: apiError(error) })),
        startWith<LoadState<GetCitiesResponse[]>>({ status: 'loading' })
      )), takeUntilDestroyed(this.destroyRef)
    ).subscribe(state => this.state.set(state));
    this.locations.apiLocationsCountriesGet({}).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: countries => { this.allCountries.set(countries); this.countryFilterReady.set(true); },
      error: error => this.filterError.set(apiError(error))
    });
    this.locations.apiLocationsContinentsGet().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: continents => this.continents.set(continents),
      error: error => this.filterError.set(apiError(error))
    });
    this.loadCities();
  }

  protected changeContinent(continentId: number | null): void {
    this.continentId.set(continentId);
    this.countryId = null;
    this.loadCities();
  }

  protected loadCities(): void {
    this.queries.next({ countryId: this.countryId ?? undefined, search: this.search.trim() || undefined, descending: this.descending, continentId: this.continentId() });
  }

  protected getCountryName(countryId: number | null | undefined): string {
    return this.allCountries().find(country => country.id === countryId)?.name ?? '';
  }
}
