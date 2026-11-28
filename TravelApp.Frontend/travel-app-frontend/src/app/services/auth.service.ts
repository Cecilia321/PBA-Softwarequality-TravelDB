import { Injectable, inject, signal } from '@angular/core';
import { catchError, of, tap } from 'rxjs';

import {
  AuthService as ApiAuthService,
  CurrentUserResponse,
  LoginRequest
} from '../api';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private api = inject(ApiAuthService);

  currentUser = signal<CurrentUserResponse | null>(null);

  loadCurrentUser() {
    return this.api.apiAuthMeGet().pipe(
      catchError(() => of(null)),
      tap(user => this.currentUser.set(user))
    );
  }

  login(request: LoginRequest) {
    return this.api.apiAuthLoginPost({
      loginRequest: request
    }).pipe(
      tap(user => this.currentUser.set(user))
    );
  }

  logout() {
    return this.api.apiAuthLogoutPost().pipe(
      tap(() => this.currentUser.set(null))
    );
  }
}