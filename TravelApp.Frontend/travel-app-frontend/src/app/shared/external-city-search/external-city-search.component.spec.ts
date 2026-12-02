import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { BASE_PATH } from '../../api';
import { ExternalCitySearchComponent } from './external-city-search.component';

describe('ExternalCitySearchComponent – PD8, FR-07/13/16', () => {
  beforeEach(() => { TestBed.configureTestingModule({
    imports: [ExternalCitySearchComponent],
    providers: [provideHttpClient(), provideHttpClientTesting(), { provide: BASE_PATH, useValue: '' }]
  }); });
  afterEach(() => TestBed.inject(HttpTestingController).verify());

  async function renderSearch() {
    const fixture = TestBed.createComponent(ExternalCitySearchComponent);
    fixture.componentRef.setInput('prefix', 'test');
    fixture.detectChanges();
    await fixture.whenStable();
    const element = fixture.nativeElement as HTMLElement;
    const input = element.querySelector<HTMLInputElement>('#test-city')!;
    const searchButton = element.querySelector<HTMLButtonElement>('button')!;
    const search = (value: string) => {
      input.value = value;
      input.dispatchEvent(new Event('input'));
      fixture.detectChanges();
      searchButton.click();
      fixture.detectChanges();
    };
    return { fixture, element, search };
  }

  it('cancels a superseded request and emits the city selected by the user', async () => {
    const { fixture, element, search } = await renderSearch();
    const selected = vi.fn();
    fixture.componentInstance.citySelected.subscribe(selected);
    const http = TestBed.inject(HttpTestingController);
    search('Rome');
    const old = http.expectOne(req => req.params.get('CityName') === 'Rome');
    search('Paris');
    expect(old.cancelled).toBe(true);
    const city = { externalCityId: 8, name: 'Paris', countryCode: 'FR' };
    http.expectOne(req => req.params.get('CityName') === 'Paris').flush([city]);
    fixture.detectChanges();
    element.querySelector<HTMLButtonElement>('.list-group button')!.click();
    expect(selected).toHaveBeenCalledWith(city);
  });

  it('distinguishes loading, failure and a valid empty result', async () => {
    const { fixture, element, search } = await renderSearch();
    const http = TestBed.inject(HttpTestingController);
    search('Rome');
    expect(element.querySelector('[role="status"]')?.textContent).toContain('Søger');
    http.expectOne(req => req.params.get('CityName') === 'Rome').flush({}, { status: 503, statusText: 'Unavailable' });
    fixture.detectChanges();
    expect(element.querySelector('[role="alert"]')?.textContent).toContain('fejl');
    expect(element.textContent).not.toContain('Der blev ikke fundet nogen byer.');
    search('Paris');
    http.expectOne(req => req.params.get('CityName') === 'Paris').flush([]);
    fixture.detectChanges();
    expect(element.textContent).toContain('Der blev ikke fundet nogen byer.');
  });
});
