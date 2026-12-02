import { Injectable, inject, signal } from '@angular/core';
import { catchError, finalize, map, Observable, of, shareReplay, tap } from 'rxjs';
import { AuthService as ApiAuthService, CurrentUserResponse, LoginRequest } from '../../api';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly api = inject(ApiAuthService);
  private readonly userState = signal<CurrentUserResponse | null>(null);
  readonly currentUser = this.userState.asReadonly();
  private sessionRevision = 0;
  private pendingSession?: Observable<CurrentUserResponse | null>;

  loadCurrentUser(): Observable<CurrentUserResponse | null> {
    if (!this.pendingSession) {
      const revision = this.sessionRevision;
      this.pendingSession = this.api.apiAuthMeGet().pipe(
        catchError(() => of(null)),
        tap(user => { if (revision === this.sessionRevision) { this.userState.set(user); } }),
        // A stale /me request must not redirect a newly signed-in user.
        map(() => this.userState()),
        finalize(() => this.pendingSession = undefined),
        shareReplay({ bufferSize: 1, refCount: false })
      );
    }
    return this.pendingSession;
  }

  login(request: LoginRequest) {
    return this.api.apiAuthLoginPost({ loginRequest: request }).pipe(
      tap(user => { this.sessionRevision++; this.userState.set(user); })
    );
  }

  logout() {
    return this.api.apiAuthLogoutPost().pipe(tap(() => this.clearSession()));
  }

  clearSession(): void {
    this.sessionRevision++;
    this.userState.set(null);
  }
}
