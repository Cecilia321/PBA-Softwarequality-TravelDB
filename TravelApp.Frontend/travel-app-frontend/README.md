# TravelApp – Angular frontend

Angular 21 (existing project version), standalone components, Bootstrap 5, RxJS, signals and the generated TypeScript Angular OpenAPI client. The existing blue palette, Danish UI, routes and backend contracts are retained.

## Run locally

From `TravelApp.Frontend/travel-app-frontend`:

```sh
npm install
# Start the existing API on https://localhost:7189 first.
npm run update-openapi
npm start
npm run build
npm test -- --watch=false
```

The development proxy continues to target the existing API. The generated `src/app/api` directory and `openapi.json` are untouched; never edit generated code by hand. The archive excludes frontend `node_modules`, `dist` and `.angular` caches. Run `npm install` rather than `npm ci` on first use: the Vitest/jsdom dependency additions could not be resolved into the lockfile in the offline environment. Commit the regenerated lockfile after installation.

## Navigation and responsibilities

```text
src/app/
  app.config.ts / app.routes.ts    # composition root and routing
  api/                            # OpenAPI-generated clients and contracts
  core/
    auth/                         # session service and navigation guard
    http/                         # consistent HTTP error presentation
    layout/navbar/                 # application navigation
  shared/
    external-city-search/         # shared location search UI, API reads, selection output
    load-state.ts                 # typed loading/success/error state
  features/
    home/
    auth/                         # login and registration + validators
    profile/                      # profile and edit profile
    trips/                        # list, create, details, history, trip card and dates
      trip-details/
        trip-details.store.ts      # page-scoped state, mutation and refresh
        trip-destinations/        # destination UI + intent events
    destinations/                 # catalogue and city details
```

Pages own their forms and workflows; presentation components receive inputs and emit intent. The city picker owns its search state because it is an independently reusable product-specific workflow. It uses the generated location client directly but does not create or modify any trip or user. The trip details store owns API mutations and server state; destination changes do not replace the page's unsaved edit draft. Simple pages use the generated client directly without pass-through services. Lazy routes, independent reads, request cancellation for filtering/search and lifecycle cleanup keep navigation and loading predictable. The backend remains authoritative for authorization, validation and persistence.

## Selected frontend tests

The tests exercise observable UI behavior, frontend feedback and integration with the existing generated HTTP client (Angular's HTTP test backend). They are not a replacement for backend black-box tests or real API/E2E/performance testing. The identifiers refer to the supplied SRS, product risks and black-box analysis.

| Specs | Requirements / partitions / risks | Focus |
| --- | --- | --- |
| `registration-validators.spec.ts` | FR-05/06, P1–P4, PD6 | Angular form validation, boundaries, Unicode letters and password characters |
| `login.component.spec.ts` | FR-02/03, P8, PD16 | DOM behavior, failed login, retry and successful session/navigation |
| `external-city-search.component.spec.ts` | FR-07/13/16, PD8 | Loading, errors, empty results, cancelling stale searches, selection output |
| `trip-date-validation.spec.ts` | FR-17/18, P6/P7, PD15 | Calendar boundaries and API UTC date convention |
| `create-trip.component.spec.ts` | FR-13/16, P5/P18, PD14 | Zero destinations, unique selection, generated request payload |
| `trip-details.store.spec.ts` | FR-13/19/20, P5/P19/P20, PD14/16 | Destination cap, duplicate write prevention, refresh, failed mutation, delete success |
| `trip-card.component.spec.ts` | FR-08/14, P10/P11/P16, PD21 | Display of status, duration, destination and empty data |
| `history.component.spec.ts` | FR-09/10/11, P12–P15, PD13 | Completed trips across pages, independently loaded countries and UI counts |
| `api-error.spec.ts` | PD8/16 | Usable errors without server exception details |

Tests use real deterministic collaborators where practical and Angular TestBed/HttpTestingController for component and HTTP-boundary behavior. There are no added Playwright tests, global stores, wrappers around every generated client or coverage targets.

## Contract observations / limitations

- FR-16 creation supports experience notes and zero to 100 destinations through `CreateTripRequest.externalCityIds`; these can now be supplied directly rather than only after creation. Dates remain optional because the actual API accepts missing dates.
- The backend compares start dates against UTC today, so frontend date feedback uses UTC, not the browser's local midnight.
- P3 lists whitespace-only passwords as invalid, but the supplied backend `PasswordValidator` explicitly accepts them if the length is valid and FR-06 allows all character types. The frontend follows the actual API and does not trim credentials. The review/black-box spreadsheet is not changed.
- Existing `UpdateTripHandler`/repository treat null/omitted dates and notes as unchanged; they cannot clear these fields. Status-only updates send only the status and do not resubmit unchanged past dates/notes. The frontend shows an explanation when clearing an existing value is attempted. No backend changes were made.
- Static TypeScript and Angular template compilation completed successfully. 51 direct assertions on the registration validators and date functions passed. The full Angular bundle and Vitest suite could not be executed: the original dependencies contain Windows-native binaries, npm DNS access failed, and Vitest/jsdom are not present. The live API was unavailable, so no regeneration or live end-to-end verification was possible. Run the above commands locally before merging.
