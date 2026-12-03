import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { afterEach, describe, expect, it } from 'vitest';
import { BASE_PATH, TripStatus } from '../../../api';
import { AuthService } from '../../../core/auth/auth.service';
import { HistoryComponent } from './history.component';

describe('HistoryComponent – P12–P15, FR-09/10/11, PD13', () => {
  afterEach(() => TestBed.inject(HttpTestingController).verify());
  it('shows independently loaded countries and only completed trips across all API pages', () => {
    TestBed.configureTestingModule({ imports: [HistoryComponent], providers: [
      provideRouter([]), provideHttpClient(), provideHttpClientTesting(), { provide: BASE_PATH, useValue: '' },
      { provide: AuthService, useValue: { currentUser: () => ({ userId: 7 }) } }
    ] });
    const fixture = TestBed.createComponent(HistoryComponent);
    fixture.detectChanges();
    const http = TestBed.inject(HttpTestingController);
    const element = fixture.nativeElement as HTMLElement;
    http.expectOne('/api/users/7/visited-countries').flush([{ id: 1, name: 'Danmark' }]);
    fixture.detectChanges();
    expect(element.textContent).toContain('Danmark');
    expect(element.textContent).toContain('Indlæser rejsehistorik');
    http.expectOne('/api/users/7/visited-cities').flush([{ id: 2, name: 'København', country: 'Danmark' }]);
    http.expectOne(req => req.url === '/api/trips/mine' && req.params.get('pageNumber') === '1').flush({
      totalCount: 2, pageSize: 1, items: [{ id: 5, status: TripStatus.Planned, cities: [{ id: 9, name: 'Planlagt by' }] }]
    });
    http.expectOne(req => req.url === '/api/trips/mine' && req.params.get('pageNumber') === '2').flush({
      totalCount: 2, pageSize: 1, items: [{ id: 6, status: TripStatus.Completed, cities: [{ id: 2, name: 'København' }] }]
    });
    fixture.detectChanges();
    expect(element.querySelectorAll('app-trip-card')).toHaveLength(1);
    expect(element.querySelector('app-trip-card')?.textContent).toContain('København, Danmark');
    expect(element.textContent).not.toContain('Planlagt by');
    expect([...element.querySelectorAll('.stat-card h2')].map(node => node.textContent?.trim())).toEqual(['1', '1', '1']);
  });
});
