import { Component, DestroyRef, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize } from 'rxjs';
import { CreateTripRequest, ExternalCityDTO, TripsService, TripStatus } from '../../../api';
import { apiError } from '../../../core/http/api-error';
import { ExternalCitySearchComponent } from '../../../shared/external-city-search/external-city-search.component';
import { utcCalendarDate, validateTripDates } from '../trip-date-validation';

@Component({
  selector: 'app-create-trip',
  imports: [FormsModule, RouterLink, ExternalCitySearchComponent],
  templateUrl: './create-trip.component.html'
})
export class CreateTripComponent {
  private readonly trips = inject(TripsService);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  protected startDate = '';
  protected endDate = '';
  protected planNotes = '';
  protected experienceNotes = '';
  protected status: TripStatus = TripStatus.Planned;
  protected readonly selectedCities = signal<ExternalCityDTO[]>([]);
  protected readonly saving = signal(false);
  protected readonly error = signal('');

  protected get today(): string {
    return utcCalendarDate();
  }

  protected addCity(city: ExternalCityDTO): void {
    if (this.saving() || !city.externalCityId || this.selectedCities().length >= 100 ||
        this.selectedCities().some(existing => existing.externalCityId === city.externalCityId)) {
      return;
    }
    this.selectedCities.update(cities => [...cities, city]);
  }

  protected removeCity(city: ExternalCityDTO): void {
    if (!this.saving()) {
      this.selectedCities.update(cities => cities.filter(existing => existing.externalCityId !== city.externalCityId));
    }
  }

  protected createTrip(): void {
    if (this.saving()) {
      return;
    }
    const validationError = validateTripDates(this.startDate, this.endDate, this.today);
    this.error.set(validationError ?? '');
    if (validationError) {
      return;
    }
    const externalCityIds: number[] = [];
    for (const city of this.selectedCities()) {
      if (city.externalCityId) {
        externalCityIds.push(city.externalCityId);
      }
    }
    const createTripRequest: CreateTripRequest = {
      startDate: this.startDate || undefined,
      endDate: this.endDate || undefined,
      planNotes: this.planNotes.trim() || undefined,
      experienceNotes: this.experienceNotes.trim() || undefined,
      status: this.status,
      externalCityIds
    };
    this.saving.set(true);
    this.trips.apiTripsPost({ createTripRequest }).pipe(
      takeUntilDestroyed(this.destroyRef), finalize(() => this.saving.set(false))
    ).subscribe({
      next: () => void this.router.navigate(['/trips']),
      error: error => this.error.set(apiError(error))
    });
  }
}
