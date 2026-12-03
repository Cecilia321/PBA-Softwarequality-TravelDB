import { Routes } from '@angular/router';

export const tripRoutes: Routes = [
  { path: '', pathMatch: 'full', loadComponent: () => import('./trips/trips.component').then(m => m.TripsComponent) },
  { path: 'create', loadComponent: () => import('./create-trip/create-trip.component').then(m => m.CreateTripComponent) },
  { path: ':id', loadComponent: () => import('./trip-details/trip-details.component').then(m => m.TripDetailsComponent) }
];
