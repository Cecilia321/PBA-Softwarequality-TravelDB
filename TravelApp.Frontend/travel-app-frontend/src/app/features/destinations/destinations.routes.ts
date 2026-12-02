import { Routes } from '@angular/router';

export const destinationRoutes: Routes = [
  { path: '', pathMatch: 'full', loadComponent: () => import('./destinations/destinations.component').then(m => m.DestinationsComponent) },
  { path: ':id', loadComponent: () => import('./city-details/city-details.component').then(m => m.CityDetailsComponent) }
];
