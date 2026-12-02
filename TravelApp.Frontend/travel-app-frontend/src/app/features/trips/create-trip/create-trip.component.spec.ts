import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { provideRouter, Router } from '@angular/router';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { BASE_PATH, TripStatus } from '../../../api';
import { ExternalCitySearchComponent } from '../../../shared/external-city-search/external-city-search.component';
import { CreateTripComponent } from './create-trip.component';

describe('CreateTripComponent – P5/P18, FR-13/16, PD14', () => {
  beforeEach(() => { TestBed.configureTestingModule({
    imports: [CreateTripComponent],
    providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting(), { provide: BASE_PATH, useValue: '' }]
  }); });
  afterEach(() => TestBed.inject(HttpTestingController).verify());

  it('creates a trip with zero destinations and uses the existing API contract', async () => {
    const fixture = TestBed.createComponent(CreateTripComponent);
    fixture.detectChanges();
    await fixture.whenStable();
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    const element = fixture.nativeElement as HTMLElement;
    element.querySelector<HTMLButtonElement>('button[type="submit"]')!.click();
    const request = TestBed.inject(HttpTestingController).expectOne({ method: 'POST', url: '/api/trips' });
    expect(JSON.parse(JSON.stringify(request.request.body))).toEqual({ status: TripStatus.Planned, externalCityIds: [] });
    request.flush({ id: 12 }, { status: 201, statusText: 'Created' });
    expect(navigate).toHaveBeenCalledWith(['/trips']);
  });

  it('includes selected destinations once and prevents duplicate selection', async () => {
    const fixture = TestBed.createComponent(CreateTripComponent);
    fixture.detectChanges();
    await fixture.whenStable();
    vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    const picker = fixture.debugElement.query(By.directive(ExternalCitySearchComponent)).componentInstance as ExternalCitySearchComponent;
    const city = { externalCityId: 7, name: 'Rome', countryCode: 'IT' };
    picker.citySelected.emit(city);
    picker.citySelected.emit(city);
    fixture.detectChanges();
    const element = fixture.nativeElement as HTMLElement;
    expect(element.textContent).toContain('1 / 100 destinationer');
    element.querySelector<HTMLButtonElement>('button[type="submit"]')!.click();
    const request = TestBed.inject(HttpTestingController).expectOne({ method: 'POST', url: '/api/trips' });
    expect(request.request.body.externalCityIds).toEqual([7]);
    request.flush({ id: 12 }, { status: 201, statusText: 'Created' });
  });
});
