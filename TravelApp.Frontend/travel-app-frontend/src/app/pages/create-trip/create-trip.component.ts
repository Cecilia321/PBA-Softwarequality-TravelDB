import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { TripsService } from '../../api';
import { apiError } from '../../shared/api-error';

@Component({
  selector: 'app-create-trip',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './create-trip.component.html'
})
export class CreateTripComponent {
  private trips = inject(TripsService);
  private router = inject(Router);

  startDate = '';
  endDate = '';
  planNotes = '';

  error = signal('');

  get today(): string {
    return new Date().toLocaleDateString('sv-SE');
  }

  createTrip() {
    this.error.set('');

    if (this.startDate < this.today) {
      this.error.set(
        'Startdato må ikke ligge før dags dato.'
      );
      return;
    }

    if (this.endDate <= this.startDate) {
      this.error.set(
        'Slutdato skal være mindst en dag efter startdato.'
      );
      return;
    }

    this.trips.apiTripsPost({
      createTripRequest: {
        startDate: this.startDate,
        endDate: this.endDate,
        planNotes: this.planNotes.trim() || undefined
      }
    }).subscribe({
      next: () => this.router.navigate(['/trips']),
      error: err => this.error.set(apiError(err))
    });
  }
}