import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { LocationsService, GetCityResponse, GetCityStatsResponse } from '../../../api';
import { apiError } from '../../../core/http/api-error';
import { LoadState } from '../../../shared/load-state';

@Component({ selector: 'app-city-details', imports: [RouterLink], templateUrl: './city-details.component.html' })
export class CityDetailsComponent implements OnInit {
  private readonly locations = inject(LocationsService);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly city = signal<GetCityResponse | null>(null);
  protected readonly stats = signal<LoadState<GetCityStatsResponse>>({ status: 'loading' });
  protected readonly error = signal('');

  ngOnInit(): void {
    const cityId = Number(this.route.snapshot.paramMap.get('id'));
    this.locations.apiLocationsCitiesCityIdGet({ cityId }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: city => this.city.set(city), error: error => this.error.set(apiError(error))
    });
    this.locations.apiLocationsCitiesCityIdStatsGet({ cityId }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: data => this.stats.set({ status: 'success', data }),
      error: error => this.stats.set({ status: 'error', message: apiError(error) })
    });
  }
}
