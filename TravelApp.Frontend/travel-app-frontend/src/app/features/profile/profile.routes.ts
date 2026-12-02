import { Routes } from '@angular/router';

export const profileRoutes: Routes = [
  { path: '', pathMatch: 'full', loadComponent: () => import('./profile/profile.component').then(m => m.ProfileComponent) },
  { path: 'edit', loadComponent: () => import('./edit-profile/edit-profile.component').then(m => m.EditProfileComponent) }
];
