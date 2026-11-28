import {
  Component,
  OnInit,
  inject,
  signal
} from '@angular/core';

import { ActivatedRoute, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';

import {
  LocationsService,
  GetCityResponse,
  GetCityStatsResponse
} from '../../api';

import { apiError } from '../../shared/api-error';

@Component({
  selector: 'app-city-details',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './city-details.component.html'
})
export class CityDetailsComponent implements OnInit {
  private locations = inject(LocationsService);
  private route = inject(ActivatedRoute);

  city = signal<GetCityResponse | null>(null);
  stats = signal<GetCityStatsResponse | null>(null);

  error = signal('');

  ngOnInit() {
    const cityId = Number(
      this.route.snapshot.paramMap.get('id')
    );

    forkJoin({
      city: this.locations.apiLocationsCitiesCityIdGet({ cityId }),
      stats: this.locations.apiLocationsCitiesCityIdStatsGet({ cityId })
    }).subscribe({
      next: result => {
        this.city.set(result.city);
        this.stats.set(result.stats);
      },
      error: err => this.error.set(apiError(err))
    });
  }
}