import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize } from 'rxjs';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { LoginRequest } from '../../../api';
import { AuthService } from '../../../core/auth/auth.service';
import { apiError } from '../../../core/http/api-error';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './login.component.html'
})
export class LoginComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  request: LoginRequest = {
    userName: '',
    password: ''
  };

  private readonly destroyRef = inject(DestroyRef);
  readonly saving = signal(false);
  readonly error = signal('');

  login() {
    if (this.saving() || !this.request.userName || !this.request.password) {
      return;
    }
    this.error.set('');
    this.saving.set(true);

    this.auth.login(this.request).pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.saving.set(false))).subscribe({
      next: () => this.router.navigate(['/profile']),
      error: err => this.error.set(apiError(err))
    });
  }
}