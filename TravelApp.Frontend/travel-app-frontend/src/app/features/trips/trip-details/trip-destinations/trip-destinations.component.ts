import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ExternalCityDTO, GetTripCityResponse } from '../../../../api';
import { ExternalCitySearchComponent } from '../../../../shared/external-city-search/external-city-search.component';

@Component({
  selector: 'app-trip-destinations',
  imports: [RouterLink, ExternalCitySearchComponent],
  templateUrl: './trip-destinations.component.html'
})
export class TripDestinationsComponent {
  readonly cities = input.required<GetTripCityResponse[]>();
  readonly busy = input(false);
  readonly addRequested = output<number>();
  readonly removeRequested = output<number>();
  protected readonly maximumDestinations = 100;

  protected addCity(city: ExternalCityDTO): void {
    if (!this.busy() && this.cities().length < this.maximumDestinations && city.externalCityId) {
      this.addRequested.emit(city.externalCityId);
    }
  }

  protected removeCity(id: number | undefined): void {
    if (!this.busy() && id) {
      this.removeRequested.emit(id);
    }
  }
}
