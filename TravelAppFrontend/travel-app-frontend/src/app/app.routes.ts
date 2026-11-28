import { Routes } from '@angular/router';

import { HomeComponent } from './pages/home/home.component';
import { LoginComponent } from './pages/login/login.component';
import { RegisterComponent } from './pages/register/register.component';
import { ProfileComponent } from './pages/profile/profile.component';
import { EditProfileComponent } from './pages/edit-profile/edit-profile.component';
import { TripsComponent } from './pages/trips/trips.component';
import { CreateTripComponent } from './pages/create-trip/create-trip.component';
import { TripDetailsComponent } from './pages/trip-details/trip-details.component';
import { HistoryComponent } from './pages/history/history.component';
import { DestinationsComponent } from './pages/destinations/destinations.component';
import { CityDetailsComponent } from './pages/city-details/city-details.component';

import { authGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: '', component: HomeComponent },

  { path: 'login', component: LoginComponent },

  { path: 'register', component: RegisterComponent },

  {
    path: 'profile',
    component: ProfileComponent,
    canActivate: [authGuard]
  },
  {
    path: 'profile/edit',
    component: EditProfileComponent,
    canActivate: [authGuard]
  },
  {
    path: 'trips',
    component: TripsComponent,
    canActivate: [authGuard]
  },
  {
    path: 'trips/create',
    component: CreateTripComponent,
    canActivate: [authGuard]
  },
  {
    path: 'trips/:id',
    component: TripDetailsComponent,
    canActivate: [authGuard]
  },
  {
    path: 'history',
    component: HistoryComponent,
    canActivate: [authGuard]
  },
  {
    path: 'destinations',
    component: DestinationsComponent
  },
  {
    path: 'destinations/:id',
    component: CityDetailsComponent
  },

  { path: '**', redirectTo: '' }
];