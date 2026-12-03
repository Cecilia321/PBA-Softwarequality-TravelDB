import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { GetTripResponse, TripStatus, UpdateTripRequest } from '../../../api';
import { tripStatusClass, tripStatusLabel } from '../trip-status-display';
import { utcCalendarDate, validateTripDates } from '../trip-date-validation';
import { TripDestinationsComponent } from './trip-destinations/trip-destinations.component';
import { TripDetailsStore } from './trip-details.store';

@Component({
  selector: 'app-trip-details',
  imports: [FormsModule, RouterLink, TripDestinationsComponent],
  providers: [TripDetailsStore],
  templateUrl: './trip-details.component.html'
})
export class TripDetailsComponent implements OnInit {
  protected readonly store = inject(TripDetailsStore);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private tripId = 0;
  protected startDate = '';
  protected endDate = '';
  protected planNotes = '';
  protected experienceNotes = '';
  protected status: TripStatus = TripStatus.Planned;
  protected readonly validationError = signal('');
  protected readonly statusLabel = tripStatusLabel;
  protected readonly statusClass = tripStatusClass;

  ngOnInit(): void {
    this.tripId = Number(this.route.snapshot.paramMap.get('id'));
    this.loadTrip();
  }

  protected loadTrip(): void {
    this.store.load(this.tripId, trip => this.applyTrip(trip));
  }

  private applyTrip(trip: GetTripResponse): void {
    this.startDate = trip.startDate?.slice(0, 10) ?? '';
    this.endDate = trip.endDate?.slice(0, 10) ?? '';
    this.planNotes = trip.planNotes ?? '';
    this.experienceNotes = trip.experienceNotes ?? '';
    this.status = trip.status ?? TripStatus.Planned;
  }

  protected saveTrip(): void {
    const state = this.store.state();
    if (state.status !== 'success') {
      return;
    }
    const original = state.trip;
    const originalStart = original.startDate?.slice(0, 10) ?? '';
    const originalEnd = original.endDate?.slice(0, 10) ?? '';
    const request: UpdateTripRequest = {};
    if (this.status !== (original.status ?? TripStatus.Planned)) {
      request.status = this.status;
    }
    if (this.startDate !== originalStart) {
      request.startDate = this.startDate || undefined;
    }
    if (this.endDate !== originalEnd) {
      request.endDate = this.endDate || undefined;
    }
    if (this.planNotes.trim() !== (original.planNotes ?? '').trim()) {
      request.planNotes = this.planNotes.trim() || undefined;
    }
    if (this.experienceNotes.trim() !== (original.experienceNotes ?? '').trim()) {
      request.experienceNotes = this.experienceNotes.trim() || undefined;
    }
    const clearingField = (originalStart && !this.startDate) || (originalEnd && !this.endDate) ||
      (original.planNotes && !this.planNotes.trim()) || (original.experienceNotes && !this.experienceNotes.trim());
    const error = clearingField
      ? 'API’et understøtter ikke at fjerne eksisterende datoer eller noter.'
      : validateTripDates(this.startDate, this.endDate, request.startDate ? utcCalendarDate() : undefined);
    this.validationError.set(error ?? '');
    if (error || this.store.busy()) {
      return;
    }
    this.store.save(this.tripId, request, trip => this.applyTrip(trip));
  }

  protected addCity(id: number): void {
    this.store.addCity(this.tripId, id);
  }

  protected removeCity(id: number): void {
    this.store.removeCity(this.tripId, id);
  }

  protected deleteTrip(): void {
    if (!this.store.busy() && confirm('Er du sikker på, at du vil slette rejsen?')) {
      this.store.delete(this.tripId, () => void this.router.navigate(['/trips']));
    }
  }
}
