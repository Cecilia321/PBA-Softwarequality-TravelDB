import { Component, inject, signal } from '@angular/core';
import {
  Router,
  RouterLink,
  RouterLinkActive
} from '@angular/router';

import { AuthService } from '../../services/auth.service';
import { apiError } from '../../shared/api-error';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './navbar.component.html'
})
export class NavbarComponent {
  auth = inject(AuthService);
  private router = inject(Router);

  menuOpen = signal(false);
  error = signal('');

  logout() {
    this.error.set('');

    this.auth.logout().subscribe({
      next: () => this.router.navigate(['/']),
      error: err => this.error.set(apiError(err))
    });
  }
}