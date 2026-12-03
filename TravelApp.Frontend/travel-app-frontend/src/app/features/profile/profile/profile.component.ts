import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { UsersService, UserProfileResponse, GetVisitedCountriesResponse } from '../../../api';
import { AuthService } from '../../../core/auth/auth.service';
import { apiError } from '../../../core/http/api-error';
import { LoadState } from '../../../shared/load-state';

@Component({ selector: 'app-profile', imports: [DatePipe, RouterLink], templateUrl: './profile.component.html' })
export class ProfileComponent implements OnInit {
  private readonly users = inject(UsersService);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly auth = inject(AuthService);
  protected readonly profile = signal<UserProfileResponse | null>(null);
  protected readonly countries = signal<LoadState<GetVisitedCountriesResponse[]>>({ status: 'loading' });
  protected readonly error = signal('');

  ngOnInit(): void {
    const userId = this.auth.currentUser()?.userId;
    if (!userId) {
      this.error.set('Du skal være logget ind.');
      return;
    }
    this.users.apiUsersUserIdGet({ userId }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: profile => this.profile.set(profile),
      error: error => this.error.set(apiError(error))
    });
    this.users.apiUsersUserIdVisitedCountriesGet({ userId }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: data => this.countries.set({ status: 'success', data }),
      error: error => this.countries.set({ status: 'error', message: apiError(error) })
    });
  }
}
