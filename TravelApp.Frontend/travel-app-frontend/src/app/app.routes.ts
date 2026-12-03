import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';

export const routes: Routes = [
  { path: '', pathMatch: 'full', loadComponent: () => import('./features/home/home/home.component').then(m => m.HomeComponent) },
  { path: 'login', loadComponent: () => import('./features/auth/login/login.component').then(m => m.LoginComponent) },
  { path: 'register', loadComponent: () => import('./features/auth/register/register.component').then(m => m.RegisterComponent) },
  { path: 'profile', canActivate: [authGuard], canActivateChild: [authGuard], loadChildren: () => import('./features/profile/profile.routes').then(m => m.profileRoutes) },
  { path: 'trips', canActivate: [authGuard], canActivateChild: [authGuard], loadChildren: () => import('./features/trips/trips.routes').then(m => m.tripRoutes) },
  { path: 'history', canActivate: [authGuard], loadComponent: () => import('./features/trips/history/history.component').then(m => m.HistoryComponent) },
  { path: 'destinations', loadChildren: () => import('./features/destinations/destinations.routes').then(m => m.destinationRoutes) },
  { path: '**', redirectTo: '' }
];
