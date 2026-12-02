import { DestroyRef, Injectable, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Observable, finalize, switchMap, tap } from 'rxjs';
import { GetTripResponse, TripsService, UpdateTripRequest } from '../../../api';
import { apiError } from '../../../core/http/api-error';

type TripLoadState =
  | { status: 'loading' }
  | { status: 'success'; trip: GetTripResponse }
  | { status: 'error'; message: string };

@Injectable()
export class TripDetailsStore {
  private readonly api = inject(TripsService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly loadState = signal<TripLoadState>({ status: 'loading' });
  private readonly pending = signal(false);
  private readonly mutationError = signal('');
  private readonly mutationMessage = signal('');
  readonly state = this.loadState.asReadonly();
  readonly busy = this.pending.asReadonly();
  readonly error = this.mutationError.asReadonly();
  readonly message = this.mutationMessage.asReadonly();

  load(tripId: number, onLoaded: (trip: GetTripResponse) => void): void {
    this.loadState.set({ status: 'loading' });
    this.api.apiTripsTripIdGet({ tripId }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: trip => {
        this.loadState.set({ status: 'success', trip });
        onLoaded(trip);
      },
      error: error => this.loadState.set({ status: 'error', message: apiError(error) })
    });
  }

  save(tripId: number, request: UpdateTripRequest, onSaved: (trip: GetTripResponse) => void): void {
    this.mutateAndRefresh(tripId, () => this.api.apiTripsTripIdPut({ tripId, updateTripRequest: request }),
      'Rejsen er blevet opdateret.', onSaved);
  }

  addCity(tripId: number, externalCityId: number): void {
    const state = this.state();
    if (state.status !== 'success' || (state.trip.cities?.length ?? 0) >= 100 || !Number.isInteger(externalCityId) || externalCityId <= 0) {
      return;
    }
    this.mutateAndRefresh(tripId, () => this.api.apiTripsTripIdCitiesExternalCityIdPost({ tripId, externalCityId }), 'Destinationen er tilføjet.');
  }

  removeCity(tripId: number, cityId: number): void {
    if (!Number.isInteger(cityId) || cityId <= 0) {
      return;
    }
    this.mutateAndRefresh(tripId, () => this.api.apiTripsTripIdCitiesCityIdDelete({ tripId, cityId }), 'Destinationen er fjernet.');
  }

  delete(tripId: number, onDeleted: () => void): void {
    if (!this.beginMutation()) {
      return;
    }
    this.api.apiTripsTripIdDelete({ tripId }).pipe(
      takeUntilDestroyed(this.destroyRef), finalize(() => this.pending.set(false))
    ).subscribe({ next: onDeleted, error: error => this.mutationError.set(apiError(error)) });
  }

  private beginMutation(): boolean {
    if (this.pending()) {
      return false;
    }
    this.pending.set(true);
    this.mutationError.set('');
    this.mutationMessage.set('');
    return true;
  }

  private mutateAndRefresh(tripId: number, operation: () => Observable<unknown>, message: string,
      onLoaded?: (trip: GetTripResponse) => void): void {
    if (!this.beginMutation()) {
      return;
    }
    let mutationSucceeded = false;
    operation().pipe(
      tap(() => { mutationSucceeded = true; }),
      switchMap(() => this.api.apiTripsTripIdGet({ tripId })),
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.pending.set(false))
    ).subscribe({
      next: trip => {
        this.loadState.set({ status: 'success', trip });
        this.mutationMessage.set(message);
        onLoaded?.(trip);
      },
      error: error => {
        if (mutationSucceeded) {
          this.loadState.set({ status: 'error', message: `${message} Visningen kunne ikke opdateres. Genindlæs siden.` });
        } else {
          this.mutationError.set(apiError(error));
        }
      }
    });
  }
}
