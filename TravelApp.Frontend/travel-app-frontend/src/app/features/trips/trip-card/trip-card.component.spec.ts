import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { describe, expect, it } from 'vitest';
import { TripStatus } from '../../../api';
import { TripCardComponent } from './trip-card.component';

describe('TripCardComponent – P10/P11/P16, FR-08/14, PD21', () => {
  it.each([
    [TripStatus.Planned, 'Planlagt'], [TripStatus.Started, 'Startet'], [TripStatus.Completed, 'Afsluttet']
  ] as const)('displays API status %s as %s', (status, label) => {
    TestBed.configureTestingModule({ imports: [TripCardComponent], providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(TripCardComponent);
    fixture.componentRef.setInput('trip', { id: 8, status, durationDays: 3, cities: [{ id: 4, name: 'Rome' }] });
    fixture.detectChanges();
    const element = fixture.nativeElement as HTMLElement;
    expect(element.querySelector('.badge')?.textContent).toBe(label);
    expect(element.textContent).toContain('Varighed: 3 dage');
    expect(element.querySelector('h4')?.textContent).toBe('Rome');
    expect(element.querySelector('a')?.getAttribute('href')).toBe('/trips/8');
  });

  it('renders a trip without destinations without mislabelling an unknown status', () => {
    TestBed.configureTestingModule({ imports: [TripCardComponent], providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(TripCardComponent);
    fixture.componentRef.setInput('trip', { id: 1, cities: [] });
    fixture.detectChanges();
    const element = fixture.nativeElement as HTMLElement;
    expect(element.querySelector('h4')?.textContent).toBe('Rejse uden destination');
    expect(element.querySelector('.badge')?.textContent).toBe('Ukendt status');
  });
});
