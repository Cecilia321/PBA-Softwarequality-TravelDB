import { Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { GetTripsResponse, GetVisitedCitiesResponse } from '../../../api';
import { tripStatusClass, tripStatusLabel } from '../trip-status-display';

@Component({
  selector: 'app-trip-card',
  imports: [RouterLink],
  host: { class: 'd-block h-100' },
  templateUrl: './trip-card.component.html'
})
export class TripCardComponent {
  readonly trip = input.required<GetTripsResponse>();
  readonly history = input(false);
  readonly visitedCities = input<GetVisitedCitiesResponse[]>([]);
  protected readonly statusLabel = tripStatusLabel;
  protected readonly statusClass = tripStatusClass;
  protected formatCalendarDate(value: string | null | undefined): string {
    if (!value) {
      return '';
    }

    const [year, month, day] = value.slice(0, 10).split('-');
    return `${day}/${month}/${year}`;
  }

  protected readonly title = computed(() => {
    const cities = this.trip().cities ?? [];
    if (cities.length === 0) {
      return 'Rejse uden destination';
    }
    return cities.map(city => {
      const country = this.history() ? this.visitedCities().find(visited => visited.id === city.id)?.country : undefined;
      return country ? `${city.name}, ${country}` : (city.name ?? '');
    }).join(', ');
  });
}
