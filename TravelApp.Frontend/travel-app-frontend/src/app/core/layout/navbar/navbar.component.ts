import { Component, DestroyRef, inject, signal } from '@angular/core';
import {
  Router,
  RouterLink,
  RouterLinkActive
} from '@angular/router';

import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize } from 'rxjs';
import { AuthService } from '../../auth/auth.service';
import { apiError } from '../../http/api-error';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './navbar.component.html'
})
export class NavbarComponent {
  protected readonly auth = inject(AuthService);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly saving = signal(false);
  private readonly router = inject(Router);

  menuOpen = signal(false);
  error = signal('');

  logout() {
    if (this.saving()) { return; }
    this.error.set('');
    this.saving.set(true);

    this.auth.logout().pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.saving.set(false))).subscribe({
      next: () => { this.menuOpen.set(false); void this.router.navigate(['/']); },
      error: err => this.error.set(apiError(err))
    });
  }
}