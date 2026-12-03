import { Component, DestroyRef, OnInit, inject, input, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Subject, catchError, map, of, startWith, switchMap } from 'rxjs';
import { ExternalCityDTO, ExternalLocationsService } from '../../api';
import { apiError } from '../../core/http/api-error';

type SearchQuery = { cityName?: string; countryCode?: string };
type SearchState =
  | { status: 'idle' | 'loading' }
  | { status: 'success'; cities: ExternalCityDTO[] }
  | { status: 'error'; message: string };

@Component({
  selector: 'app-external-city-search',
  imports: [FormsModule],
  templateUrl: './external-city-search.component.html'
})
export class ExternalCitySearchComponent implements OnInit {
  private readonly api = inject(ExternalLocationsService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly searches = new Subject<SearchQuery>();
  readonly prefix = input.required<string>();
  readonly cityInputId = input<string>();
  readonly countryInputId = input<string>();
  readonly selectionLabel = input('Vælg');
  readonly disabled = input(false);
  readonly citySelected = output<ExternalCityDTO>();
  protected readonly state = signal<SearchState>({ status: 'idle' });
  protected cityName = '';
  protected countryCode = '';

  ngOnInit(): void {
    this.searches.pipe(
      switchMap(query => this.api.apiExternalLocationsCitiesGet(query).pipe(
        map((cities): SearchState => ({ status: 'success', cities })),
        catchError(error => of<SearchState>({ status: 'error', message: apiError(error) })),
        startWith<SearchState>({ status: 'loading' })
      )),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(state => this.state.set(state));
  }

  protected search(): void {
    const cityName = this.cityName.trim();
    const countryCode = this.countryCode.trim();
    if (this.disabled() || (!cityName && !countryCode)) {
      return;
    }
    this.searches.next({ cityName: cityName || undefined, countryCode: countryCode || undefined });
  }

  protected select(city: ExternalCityDTO): void {
    if (!this.disabled() && city.externalCityId && city.externalCityId > 0) {
      this.citySelected.emit(city);
    }
  }
}
