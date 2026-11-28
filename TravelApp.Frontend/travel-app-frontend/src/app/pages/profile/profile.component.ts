import {
  Component,
  OnInit,
  inject,
  signal
} from '@angular/core';

import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';

import {
  UsersService,
  UserProfileResponse,
  GetVisitedCountriesResponse
} from '../../api';

import { AuthService } from '../../services/auth.service';
import { apiError } from '../../shared/api-error';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [DatePipe, RouterLink],
  templateUrl: './profile.component.html'
})
export class ProfileComponent implements OnInit {
  private users = inject(UsersService);

  auth = inject(AuthService);

  profile = signal<UserProfileResponse | null>(null);
  countries = signal<GetVisitedCountriesResponse[]>([]);

  error = signal('');

  ngOnInit() {
    const userId = Number(this.auth.currentUser()?.userId);

    if (!Number.isInteger(userId) || userId <= 0) {
      this.error.set('Du skal være logget ind.');
      return;
    }

    forkJoin({
      profile: this.users.apiUsersUserIdGet({
        userId: userId
      }),

      countries: this.users.apiUsersUserIdVisitedCountriesGet({
        userId: userId
      })
    }).subscribe({
      next: result => {
        this.profile.set(result.profile);
        this.countries.set(result.countries);
      },

      error: err => this.error.set(apiError(err))
    });
  }
}