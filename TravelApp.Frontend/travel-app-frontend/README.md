# TravelApp – Angular frontend

Angular 21 (existing project version), standalone components, Bootstrap 5, RxJS, signals and the generated TypeScript Angular OpenAPI client. The existing blue palette, Danish UI, routes and backend contracts are retained.

## Run locally

Make sure the API is running at `https://localhost:7189`.

From `TravelApp.Frontend/travel-app-frontend`:

```bash
npm ci
npm start
```

Open the application at `https://localhost:4200`.

## Build

```bash
npm run build
```

## Update the OpenAPI client

If the backend API contract changes, start the API and run:

```bash
npm run update-openapi
```

The generated client is located in `src/app/api`. Never edit generated code by hand.

Regenerating the OpenAPI client is not required for normal application startup or end-to-end testing.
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

## Contract observations / limitations

- FR-16 creation supports experience notes and zero to 100 destinations through `CreateTripRequest.externalCityIds`; these can now be supplied directly rather than only after creation. Dates remain optional because the actual API accepts missing dates.
- The backend compares start dates against UTC today, so frontend date feedback uses UTC, not the browser's local midnight.
- P3 lists whitespace-only passwords as invalid, but the supplied backend `PasswordValidator` explicitly accepts them if the length is valid and FR-06 allows all character types. The frontend follows the actual API and does not trim credentials. The review/black-box spreadsheet is not changed.
- Existing `UpdateTripHandler`/repository treat null/omitted dates and notes as unchanged; they cannot clear these fields. Status-only updates send only the status and do not resubmit unchanged past dates/notes. The frontend shows an explanation when clearing an existing value is attempted. No backend changes were made.
