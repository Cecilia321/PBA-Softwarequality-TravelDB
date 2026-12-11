# Angular Architecture and Development

## Responsibilities and boundaries

Angular is a browser-side client. It communicates with ASP.NET Core Web API through OpenAPI-generated HTTP clients and contracts. It does not reference .NET handlers, Domain models, repository Data objects or persistence entities. API authorization and Domain validation remain authoritative; browser validation improves usability only.

```mermaid
flowchart TD
  Route[Router / feature page] --> Page[Page state and coordination]
  Page --> Section[Focused section components]
  Section --> Leaf[Small UI components]
  Page --> Client[Generated OpenAPI client]
  Client -->|HTTP JSON| API[ASP.NET Core API]
  API --> Handler[Application handler]
```

Use standalone components, directives and pipes; bootstrap with `bootstrapApplication`, configure application-wide providers with `app.config.ts`, and organize routes in `app.routes.ts` and feature route files. Prefer lazy feature routes (`loadChildren` or `loadComponent`) when they improve initial loading. Use route guards for navigation UX, never as the sole security boundary.

## Feature ownership and organization

Place related feature implementation, templates, styles, tests and UI-only models together. Keep generator-owned API clients and transport models in a distinct output location; do not duplicate or hand-edit them. Name files using hyphen-separated words and a shared filename stem. New Angular CLI projects use short filenames; keep an established consistent naming convention when integrating. The following is illustrative, not a required workspace path or domain.

```text
src/app/
  app.ts
  app.html
  app.config.ts
  app.routes.ts
  core/
    http/
      auth-interceptor.ts
      http-error-presentation.ts
  shared/
    empty-state/
      empty-state.ts
      empty-state.html
      empty-state.css
      empty-state.spec.ts
  generated-api/             # tool-owned; illustrative location
    ...
  records/
    records.routes.ts
    record-list/
      record-list.ts
      record-list.html
      record-list.css
      record-list.spec.ts
      record-filters/
        record-filters.ts
        record-filters.html
      record-table/
        record-table.ts
        record-table.html
        record-table.css
    record-details/
      record-details.ts
      record-details.html
      record-details.spec.ts
```

Generated clients and model names/locations are determined by the configured generator. Feature pages consume them directly or through a justified presentation adapter. Regenerate with `npm run update-openapi` against the running API; see [Angular Frontend Development](Angular-Architecture-and-Development.md#3-generated-openapi-clients-and-progressive-rendering). OpenAPI and Scalar are the specification and documentation standards. Feature names and nesting should reflect the actual product. Do not create global `components/`, `services/` and `models/` dumping grounds. Use `core/` only for app-wide infrastructure and `shared/` only for genuinely reusable UI/utilities. Avoid folders for one file unless needed for component colocation or meaningful grouping. Aim for page → section → small component, typically two or three component levels; this is a readability guideline, not a hard limitation. Avoid cross-feature imports into private implementation; expose deliberately shared contracts when needed. Do not create a service, facade or library solely to satisfy a folder template.

## Page orchestration and state

A routed page owns screen-level state and coordination: start independent data loads concurrently, render the shell immediately, pass typed state down and receive meaningful events up. Sections render one cohesive part; leaf components render focused UI and do not fetch data by default. A section may own independent state when its lifecycle genuinely differs. Use signals for local state, `computed` for derived state, and RxJS for asynchronous HTTP and event streams. Keep state private when not used in templates; expose read-only state to consumers. No caching or global state library by default. Introduce feature-scoped state only when coordination actually requires it.

Keep presentation state (loading, error, empty, data, saving) explicit per independent section. Avoid blocking the entire screen with a route resolver or combined request unless data is essential to rendering the route. Do not show empty state while loading or after an error. Cancel obsolete requests and dispose subscriptions with Angular lifecycle-aware mechanisms.

## Deployment boundary

Angular may be hosted with the API (static browser assets plus SPA fallback), or independently. This is a deployment decision, not a reason to change logical layers. Use same-origin relative `/api` URLs where feasible; for a separate origin configure explicit CORS, trusted authentication and the API base URL. Keep all secrets server-side. See the development guidance below and [Azure DevOps and CI/CD](../Operations/Azure-DevOps-and-CICD.md).

References: [Angular style guide](https://angular.dev/style-guide), [components](https://angular.dev/guide/components), [routing](https://angular.dev/guide/routing), [signals](https://angular.dev/guide/signals).

## 1. Toolchain and coding conventions

Use Angular 22, TypeScript 6.0, RxJS and Bootstrap 5.x. Pin versions in `package.json` and commit the lockfile. Angular 22 supports Node.js `^22.22.3 || ^24.15.0 || ^26.0.0`, TypeScript `>=6.0.0 <6.1.0` and RxJS `^6.5.3 || ^7.4.0`; prefer an approved supported Node LTS and RxJS 7. Verify the [official compatibility table](https://angular.dev/reference/versions) when updating. Use the workspace-local CLI. Prefer the standard Angular application builder; do not introduce custom build tooling without a need.

```bash
npm ci
npm start
npm test -- --watch=false
npm run build
```

The commands assume the standard package scripts; inspect `package.json`. For a new workspace use `npx @angular/cli@22 new <application-name>` and replace the placeholder before execution. Enable strict TypeScript and strict template checking. Avoid `any`, unchecked casts, non-null assertions without proof, and vague names. Use full braces for control flow, readable methods, one concept per file, descriptive lowerCamelCase variables/functions and PascalCase types/classes. Prefer `const` unless reassignment is needed. Use `readonly` where appropriate. Prefer pure transformations and straightforward loops where clarity wins. Use `===`/`!==` for comparisons; TypeScript syntax differs from C# conventions. Prefer `inject()` for Angular dependency injection, declare injected dependencies as `private readonly`, and group Angular-specific fields before methods. Use `protected` for template-only members. Do not force C# naming/collection rules onto TypeScript.

## 2. Feature folders and component structure

Follow the feature tree above. Co-locate `record-list.ts`, `record-list.html`, `record-list.css` and `record-list.spec.ts`. Use standalone components with explicit imports, external templates/styles for meaningful UI and short inline templates only for truly small components. Avoid global folders grouped solely by technical type. Keep the route page as the screen coordinator; sections receive state, leaf components communicate with inputs and outputs. Prefer shallow component trees and feature-owned presentation logic consuming generated API clients and contracts.

```typescript
import { Component, input, output } from '@angular/core';
import { RecordResponse } from '../../../generated-api';

@Component({
  selector: 'app-record-table',
  templateUrl: './record-table.html',
  styleUrl: './record-table.css',
})
export class RecordTable {
  readonly records = input.required<readonly RecordResponse[]>();
  readonly recordSelected = output<number>();
}
```

```html
@for (record of records(); track record.id) {
  <button type="button" class="btn btn-outline-primary" (click)="recordSelected.emit(record.id)">
    {{ record.name }}
  </button>
} @empty {
  <p>No records found.</p>
}
```

The `RecordResponse` example represents a neutral HTTP response, not an EF entity. Import it from the generated output. In all examples, `generated-api`, `RecordsApi`, `RecordResponse` and `getRecords()` illustrate possible generator output; use the actual generated import paths, names and signatures. Do not create these types or clients manually. Use meaningful input and output names, never generic `data` or `onClick` unless the component is genuinely generic. Do not mutate parent inputs; emit intent or events. Use stable unique tracking keys; use `$index` only for static lists where identity never changes. Avoid complex inline expressions, side effects and expensive methods in templates; move derivation to `computed` or focused pure code. Angular 22 uses OnPush and zoneless defaults for new applications; keep state updates compatible with reactive change detection, avoid relying on implicit mutable updates or Zone.js timing. See [Angular v22 release](https://blog.angular.dev/announcing-angular-v22-c52bb83a4664).

## 3. Generated OpenAPI clients and progressive rendering

### API specification and client generation

The ASP.NET Core Web API owns the HTTP contract. OpenAPI is the machine-readable specification; Scalar is the interactive API documentation that renders it. Angular consumes generated API clients and Request/Response models, not handwritten copies. The OpenAPI JSON, not the Scalar HTML page, is the input to the generator. See [Backend Architecture](../Architecture/Backend-Architecture.md) for API metadata responsibilities.

**Update procedure** (initial setup and after an API contract change):

1. Start the backend API from its actual startup project, e.g. `dotnet run`. Keep it running in a separate terminal. Confirm the correct local OpenAPI JSON endpoint/document and development configuration.
2. Open a terminal in the frontend project containing `package.json`. If dependencies are missing, run `npm install` first.
3. Execute the repository's generation script:

```bash
npm run update-openapi
```

4. Confirm generation succeeded. Review changed/removed methods, types and any diagnostics. Update Angular consumers and tests to use the regenerated signatures, then build and run relevant tests. Review compatibility for other clients before releasing a breaking API change.

`update-openapi` is a project-defined npm script, not an Angular built-in command. It retrieves the configured OpenAPI JSON and regenerates the clients and models. If missing, inspect the repository and establish the script using a compatible, pinned generator, explicit document URL or artifact, configuration and output location. Do not invent a fixed port, generator, schema version, authentication scheme, file naming or generated path. Record the actual setup in the adopting project. The generator must fail clearly for unavailable/invalid specifications or failed generation; do not silently proceed with stale contracts. Use trusted local HTTPS and authorized specification access; never disable certificate validation or embed secrets. Do not fetch a production document by default.

Generated output is tool-owned: never manually edit it, including imports, models, URLs or generated configuration. Fix the API metadata or generator settings, regenerate, and review the resulting changes. Follow the repository's version-control policy for generated artifacts; either commit deterministic output and verify freshness or regenerate from the matching specification during build. Pin generator/dependency versions and avoid unrelated generated churn. Keep generated output separate from feature-owned files.

### Consuming generated clients

Register Angular HTTP providers and the generator's required base URL/auth configuration in the application's composition/configuration code. Follow actual generated signatures and return types; the examples below assume an injectable client with Observable-returning operations. Do not assume all generators use that shape. Feature pages may inject generated clients directly. Add a feature-local adapter only for genuine UI coordination, transformations or shared presentation concerns; do not recreate endpoint URLs, HTTP methods or transport models. UI-only form/view/state models remain permitted; map explicitly when they differ from the API. Generated types describe serialized data but do not validate runtime JSON. Match nullability, optionality, casing, date/time and error semantics to the authoritative specification. Use configured interceptors for shared transport policy as appropriate.

```typescript
// Illustrative direct use of a generated client; import actual generator exports.
import { inject } from '@angular/core';
import { RecordsApi } from '../generated-api';

// Inside a component or an injectable feature coordinator:
private readonly recordsApi = inject(RecordsApi);
```

### Progressive rendering


A page should render its shell immediately and load each independent section without waiting for the others. Use signals for state; use `switchMap` for refresh/search streams where later requests supersede earlier ones, `takeUntilDestroyed` or `AsyncPipe` for cleanup, and `finalize` for loading cleanup if it is safe for concurrent requests. Use `exhaustMap` or disable the save button for overlapping submissions; do not cancel writes indiscriminately or retry non-idempotent requests automatically. Do not subscribe twice to a cold HTTP observable unless intentionally making two requests.

Example: a page refresh stream, cancelling obsolete loads and keeping errors local (one independent section):

```typescript
import { Component, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { catchError, map, of, startWith, Subject, switchMap } from 'rxjs';
import { RecordsApi, RecordResponse } from '../../generated-api';
import { RecordTable } from './record-table/record-table';

type RecordsState =
  | { status: 'loading' }
  | { status: 'success'; records: RecordResponse[] }
  | { status: 'error'; message: string };

@Component({
  selector: 'app-record-list',
  imports: [RecordTable],
  templateUrl: './record-list.html',
})
export class RecordList implements OnInit {
  private readonly recordsApi = inject(RecordsApi);
  private readonly destroyRef = inject(DestroyRef);
  private readonly refreshRequests = new Subject<void>();
  protected readonly recordsState = signal<RecordsState>({ status: 'loading' });

  ngOnInit(): void {
    this.refreshRequests.pipe(
      startWith(undefined),
      switchMap(() => this.recordsApi.getRecords().pipe(
        map((records): RecordsState => ({ status: 'success', records })),
        catchError((error: HttpErrorResponse) => {
          const message = error.status === 0
            ? 'Unable to connect. Please try again.'
            : 'Unable to load records. Please try again.';
          return of<RecordsState>({ status: 'error', message });
        }),
        startWith<RecordsState>({ status: 'loading' }),
      )),
      takeUntilDestroyed(this.destroyRef),
    ).subscribe((state) => this.recordsState.set(state));
  }

  protected refresh(): void {
    this.refreshRequests.next();
  }
}
```

```html
<section aria-labelledby="records-heading">
  <div class="d-flex justify-content-between align-items-center gap-3 mb-3">
    <h1 id="records-heading" class="h3 mb-0">Records</h1>
    <button class="btn btn-outline-secondary" type="button" (click)="refresh()">Refresh</button>
  </div>
  @let state = recordsState();
  @if (state.status === 'loading') {
    <div role="status" class="spinner-border"><span class="visually-hidden">Loading records</span></div>
  } @else if (state.status === 'error') {
    <div role="alert" class="alert alert-danger">{{ state.message }}</div>
  } @else {
    <app-record-table [records]="state.records" />
  }
</section>
```

Add a separate stream/state for each independent section. Do not use `forkJoin` to gate the whole page unless the combined data is genuinely required. Keep errors inside each inner stream so a failed load does not permanently terminate refresh. `httpResource` and Signal Forms are available in Angular 22; adopt stable APIs when they simplify the actual feature, not just for novelty. Do not mix multiple state approaches unnecessarily. See [HTTP](https://angular.dev/guide/http), [signals](https://angular.dev/guide/signals), [RxJS interop](https://angular.dev/ecosystem/rxjs-interop).

## 4. Forms, validation, and error handling

Prefer typed reactive forms for established workflows; Angular 22 stable Signal Forms are an alternative for new features if consistent with the project. Do not mix form approaches on a single field. Keep forms and validators near the owning feature, labels associated with controls, and meaningful validation feedback near the field. Mark invalid fields using Bootstrap classes and accessible descriptions; disable duplicate submissions while saving. Do not use client-side validation as a security control. Map server validation failures back to fields where appropriate.

Handle `HttpErrorResponse` at the page or owning feature. Use the documented API error body (prefer ProblemDetails for new APIs). Map 400/422 to validation as defined by the API, 401 to authentication, 403 to access denied, 404 to missing resource and 409 to conflicts. Show safe messages, not raw response bodies or stack traces. For network failures (`status === 0`) offer retry where safe; 5xx gets a generic message and correlation ID if provided. Preserve the user's entered values on failure. Functional HTTP interceptors are suitable for shared authentication, correlation or narrowly defined cross-cutting transport policy; do not swallow errors or display duplicate notifications from interceptors and pages. Global `ErrorHandler` is reserved for unexpected client errors. Browser exceptions are not server `ILogger<T>` exceptions.

## 5. Bootstrap, CSS, and accessibility

Install Bootstrap as a project dependency and load its CSS once globally (e.g. `angular.json` styles). Prefer Bootstrap grid, flex, spacing, buttons, forms, alerts and spinners before custom CSS. Do not add Bootstrap JavaScript globally unless a specific widget needs it; Angular should own interactive state. Use an Angular-compatible accessible widget or a carefully managed integration when necessary. Avoid jQuery, direct DOM manipulation and duplicate event handlers. CSS is component-local by default; use feature-prefixed descriptive classes for custom styling (`records-table`, `records-toolbar`). Keep app-wide theme tokens and Bootstrap overrides in global styles. Avoid `::ng-deep`, disabling encapsulation or `!important` as default styling strategies. Prefer CSS variables, host classes or documented component inputs.

```html
<div class="row g-3">
  <div class="col-12 col-lg-8">
    <section class="card p-3 records-panel">...</section>
  </div>
  <div class="col-12 col-lg-4">
    <aside class="card p-3">...</aside>
  </div>
</div>
```

Use semantic HTML, keyboard-accessible native controls, labels, meaningful focus order, visible focus and accessible loading/error announcements. Ensure responsive layout and adequate contrast. Do not use color alone to communicate state. Prefer Angular bindings over manual HTML injection; never bypass sanitization for arbitrary content. See [Bootstrap documentation](https://getbootstrap.com/docs/5.3/getting-started/introduction/) and [Angular accessibility](https://angular.dev/best-practices/a11y).

## 6. Routing, configuration, and performance

Use feature-local route definitions and lazy loading where useful. Use `RouterLink` for client navigation, route parameters for URL-addressable state, and guards for UX only. Avoid app-wide singleton state for page state. Use `computed` rather than effects for derived values; use effects only for genuine side effects. Avoid repeated network calls from template evaluation. Measure before optimizing; defer expensive optional UI when justified and use pagination/virtualization only when needed. No caching by default. Browser configuration is public: API base URLs and public OAuth client IDs are acceptable; credentials, tokens in source, connection strings and API secrets are not. Prefer same-origin API requests and approved development proxy; for separate origins use narrowly scoped CORS and appropriate auth/CSRF protections. Never trust client-supplied identity or permissions.

## 7. Testing and review

Use Vitest with Angular TestBed; co-locate specs. Test visible states, inputs/outputs, validation, interactions, stale response cancellation, HTTP error handling and routing as relevant. Use Playwright for selected critical integrated journeys. Derive these tests from the documented requirements, product risks and test cases in [Requirements and Test Analysis](../Testing/Requirements-and-Test-Analysis.md); verify actual generated client/API compatibility where relevant. Run a focused test/build after changes. Check [Testing Standards](../Testing/Unit-Testing-Standards.md), [Exceptions and Error Handling](../Architecture/API-and-Error-Handling.md), and [Logging and Diagnostics](../Operations/Logging-and-Diagnostics.md).
