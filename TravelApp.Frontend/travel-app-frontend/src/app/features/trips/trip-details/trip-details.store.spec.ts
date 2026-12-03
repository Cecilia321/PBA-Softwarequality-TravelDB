import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { BASE_PATH, GetTripResponse, TripStatus } from '../../../api';
import { TripDetailsStore } from './trip-details.store';

describe('TripDetailsStore – P5/P19/P20, PD14/PD16', () => {
  let store: TripDetailsStore;
  let http: HttpTestingController;
  const tripId = 12;
  const url = '/api/trips/12';

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [TripDetailsStore, provideHttpClient(), provideHttpClientTesting(), { provide: BASE_PATH, useValue: '' }] });
    store = TestBed.inject(TripDetailsStore);
    http = TestBed.inject(HttpTestingController);
  });
  afterEach(() => http.verify());

  function loadTrip(cityCount = 0): GetTripResponse {
    const trip = { id: tripId, status: TripStatus.Planned, cities: Array.from({ length: cityCount }, (_, index) => ({ id: index + 1 })) };
    store.load(tripId, () => undefined);
    http.expectOne({ method: 'GET', url }).flush(trip);
    return trip;
  }

  it('P5: blocks adding a 101st destination in the UI workflow', () => {
    loadTrip(100);
    store.addCity(tripId, 101);
    http.expectNone({ method: 'POST', url: `${url}/cities/101` });
    expect(store.busy()).toBe(false);
  });

  it('P5: accepts the 100th destination, suppresses concurrent writes and refreshes the API state', () => {
    const trip = loadTrip(99);
    store.addCity(tripId, 100);
    const pending = http.expectOne({ method: 'POST', url: `${url}/cities/100` });
    store.addCity(tripId, 101);
    http.expectNone({ method: 'POST', url: `${url}/cities/101` });
    expect(store.busy()).toBe(true);
    pending.flush(null, { status: 204, statusText: 'No Content' });
    const updated = { ...trip, cities: [...(trip.cities ?? []), { id: 100 }] };
    http.expectOne({ method: 'GET', url }).flush(updated);
    expect(store.state()).toEqual({ status: 'success', trip: updated });
    expect(store.busy()).toBe(false);
  });

  it('keeps the previous data when a mutation is rejected by the API', () => {
    const trip = loadTrip();
    store.save(tripId, { status: TripStatus.Completed }, vi.fn());
    http.expectOne({ method: 'PUT', url }).flush({ error: 'Rejsen kunne ikke opdateres.' }, { status: 400, statusText: 'Bad Request' });
    expect(store.state()).toEqual({ status: 'success', trip });
    expect(store.error()).toBe('Rejsen kunne ikke opdateres.');
    expect(store.busy()).toBe(false);
  });

  it('P20: navigates only after successful deletion, not on request start', () => {
    loadTrip();
    const deleted = vi.fn();
    store.delete(tripId, deleted);
    const pending = http.expectOne({ method: 'DELETE', url });
    expect(deleted).not.toHaveBeenCalled();
    pending.flush(null, { status: 204, statusText: 'No Content' });
    expect(deleted).toHaveBeenCalledOnce();
  });
});
