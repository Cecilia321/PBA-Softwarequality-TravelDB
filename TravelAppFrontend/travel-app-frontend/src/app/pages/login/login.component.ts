import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { LoginRequest } from '../../api';
import { AuthService } from '../../services/auth.service';
import { apiError } from '../../shared/api-error';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './login.component.html'
})
export class LoginComponent {
  private auth = inject(AuthService);
  private router = inject(Router);

  request: LoginRequest = {
    userName: '',
    password: ''
  };

  error = signal('');

  login() {
    this.error.set('');

    this.auth.login(this.request).subscribe({
      next: () => this.router.navigate(['/profile']),
      error: err => this.error.set(apiError(err))
    });
  }
}