# Integration, System and Acceptance Testing

Select levels and evidence using [Requirements and Test Analysis](Requirements-and-Test-Analysis.md). Apply [Unit Testing Standards](Unit-Testing-Standards.md) for shared test quality and explicit setup.

## Integration tests

Use an isolated SQL Server database with the actual application schema provisioned through reviewed T-SQL scripts, not EF migrations or `EnsureCreated`. Never use production databases for automated tests or destructive testing; do not run destructive cases against shared Dev or other uncontrolled environments. Use independent test data and deterministic cleanup. Select relevant tests for provider-specific query translation, projections, mappings, key generation, constraint violations, concurrency, persistence timing and atomicity according to requirements and risk. An in-memory EF provider is not a substitute for SQL Server relational behavior.

For relevant atomicity requirements, verify staged writes are not visible to independent readers before commit under the intended isolation, that related writes persist together on success, and that no partial writes persist on failure. For exceptional explicit transactions, verify rollback of earlier writes when a later step fails, and verify generated values only after success. Test appropriate isolation, immediate commands and retry behavior only when the use case actually requires them. Never replay unsafe writes merely to exercise retries.

Integration tests may also cover serialization, real file parsing, API endpoint wiring, exception mapping and real external integrations where necessary. Separate unit, integration and component tests; prefer isolation to `[Collection("Sequential")]`, using it only when shared state requires serialization. Report what was run, passed, failed or could not run.

### Integration scope and evidence

Narrow integration verifies one real boundary with irrelevant dependencies substituted; broad integration verifies a meaningful flow across several real collaborating components. Choose the scope that proves the identified risk with appropriate feedback cost. Use actual HTTP pipeline/serialization and endpoint wiring for API tests (e.g. `WebApplicationFactory` where compatible); authentication and authorization tests must exercise the relevant enforcement, not just an always-authorized mock. Verify status codes, response schemas, nullability, validation, error mapping, identity and ownership according to agreed contracts. Check OpenAPI document accuracy and generated client compatibility against the actual API; a mocked frontend transport test cannot prove that. Test managed dependencies such as isolated SQL Server realistically; use controlled external service test environments or representative protocol stubs for failure cases where live services are impractical. State what is substituted and which real contract remains unverified. Test data/credentials must be isolated and approved. Test API integrations and transactions at the relevant risk level even when unit tests cover the same business rule.

## Angular component and HTTP tests

Use Angular CLI's Vitest runner and Angular TestBed. Keep `*.spec.ts` beside the subject. Use `describe('SubjectTests', ...)` and `it('Subject_WhenCondition_ShouldExpectedBehavior', ...)`; these are suite and test names, not TypeScript test classes. Use AAA and descriptive variables. Test visible loading, empty, error and success states, inputs/outputs, form validation and user interaction. Use `fixture.componentRef.setInput()` for signal inputs and await `fixture.whenStable()` after state updates. Use `provideHttpClient()` followed by `provideHttpClientTesting()` and `HttpTestingController` for HTTP tests; verify outstanding requests after each test. Do not mock the component under test or test framework internals. Use generated API clients/contracts; do not write handwritten duplicate clients/models for tests. Test feature-owned behavior and meaningful configured transport/contract integration, not generated boilerplate. See [Angular testing](https://angular.dev/guide/testing) and [HTTP testing](https://angular.dev/guide/http/testing).

### Component example (colocated `record-table.spec.ts`)

```typescript
import { TestBed } from '@angular/core/testing';
import { describe, expect, it } from 'vitest';
import { RecordTable } from './record-table';

describe('RecordTableTests', () => {
  it('Render_WhenRecordsAreProvided_ShouldDisplayRecordNames', async () => {
    // Arrange
    await TestBed.configureTestingModule({ imports: [RecordTable] }).compileComponents();
    const fixture = TestBed.createComponent(RecordTable);
    fixture.componentRef.setInput('records', [{ id: 1, name: 'Example record' }]);

    // Act
    await fixture.whenStable();

    // Assert
    expect(fixture.nativeElement.textContent).toContain('Example record');
  });
});
```

### Configured generated HTTP client example (feature-owned contract check)

Illustrative generator-specific names and signatures only; import actual generated exports and configure their documented base URL/provider (the sample assumes a same-origin client whose generated operation resolves to `/api/records` without further provider setup). This check protects a documented application transport contract, not the generator itself; real API integration is still required when that boundary matters.

```typescript
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { RecordsApi } from '../generated-api';

describe('RecordsApiTests', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
  });

  afterEach(() => TestBed.inject(HttpTestingController).verify());

  it('GetRecords_WhenRequestSucceeds_ShouldReturnRecords', async () => {
    // Arrange
    const recordsApi = TestBed.inject(RecordsApi);
    const httpTestingController = TestBed.inject(HttpTestingController);
    const expectedRecords = [{ id: 1, name: 'Example record' }];

    // Act
    const recordsPromise = firstValueFrom(recordsApi.getRecords());
    const request = httpTestingController.expectOne({ method: 'GET', url: '/api/records' });
    request.flush(expectedRecords);

    // Assert
    expect(await recordsPromise).toEqual(expectedRecords);
  });
});
```

Run `npm test -- --watch=false` (if the standard script invokes Angular CLI) and `dotnet test` using the actual backend solution/test paths. Do not claim a test passed unless it was executed. Test the page's own independent loading/error states, refresh cancellation and save guards; include an integration test for API contract compatibility and browser journeys where needed.

## System, end-to-end and acceptance testing

Use Playwright for selected complete browser journeys. For the .NET suite, `Microsoft.Playwright.Xunit.v3` provides xUnit v3 integration; install only compatible versions and required browsers/dependencies using the installed Playwright tooling. See [Playwright .NET test runners](https://playwright.dev/dotnet/docs/test-runners) and [installation](https://playwright.dev/dotnet/docs/intro). Run the actual Angular/API and required isolated services against a documented environment, with test accounts and independent data. Use semantic locators (role/label), stable test IDs where needed, auto-waiting assertions rather than arbitrary sleeps, fresh browser contexts, controlled authentication state, cleanup and traces/screenshots on failure with sensitive data protected. Do not substitute the entire backend in a test claimed to be E2E; browser tests with stubbed transport may be valuable component/system-slice tests, but label evidence accurately. Shared fixtures can provision environment and browser infrastructure without coupling individual cases or test order. Keep full journeys focused on critical paths and important failures that need browser-level evidence, not every input partition. Multiple user actions may constitute one complete scenario.

System tests verify the integrated product, including requirements for security, performance/load/stress, usability/accessibility, reliability/recovery and concurrency where relevant; select tools and environments by the required evidence. UAT and OAT use agreed scenarios with relevant stakeholders/operations owners, not merely a green automation suite. Use [Requirements and Test Analysis](Requirements-and-Test-Analysis.md#7-non-functional-and-acceptance-test-planning) for test planning, measurable criteria and traceability.

## Test project organization

Test responsibilities determine grouping, not physical project placement. The following names and directories are illustrative: replace `SolutionName` with the actual solution name, group by real features and preserve the existing architecture. Separate projects are useful for distinct dependencies, execution costs and CI filters but not mandatory.

```text
SolutionName.Tests/
  SolutionName.Tests.EndToEndTests/
    SolutionName.Tests.EndToEndTests.csproj
    Playwright/
      Authentication/
        LoginTests.cs
      Records/
        CreateRecordTests.cs
        UpdateRecordTests.cs
      Fixtures/
        PlaywrightFixture.cs
  SolutionName.Tests.IntegrationTests/
    SolutionName.Tests.IntegrationTests.csproj
    API/
      Authentication/
        LoginEndpointTests.cs
      Records/
        CreateRecordEndpointTests.cs
        GetRecordEndpointTests.cs
      Fixtures/
        ApiApplicationFactory.cs
    Infrastructure/
      DatabaseTests/
        Records/
          RecordRepositoryTests.cs
        Transactions/
          UnitOfWorkTests.cs
        Fixtures/
          DatabaseFixture.cs
      ExternalAPITests/
        ExternalService/
          ExternalServiceClientTests.cs
          ExternalServiceResponseMappingTests.cs
  SolutionName.Tests.UnitTests/
    SolutionName.Tests.UnitTests.csproj
    Records/
      CreateRecordHandlerTests.cs
      UpdateRecordHandlerTests.cs
      RecordNameRulesTests.cs
    Shared/
      ValidationRulesTests.cs
<frontend workspace>/
  src/app/records/record-list/record-list.spec.ts
  src/app/records/record-list/record-table/record-table.spec.ts
```

| Group | Responsibility | Example |
| --- | --- | --- |
| UnitTests | Domain and application behavior, deterministic isolated tests | Verify validation boundaries. |
| IntegrationTests/API | Actual HTTP contracts, authentication/authorization, status/error bodies, serialization | Verify a valid create request returns its documented status. |
| IntegrationTests/Infrastructure/DatabaseTests | Real provider behavior, SQL operations, atomicity, constraints | Verify a single Unit of Work commit persists all staged changes. |
| IntegrationTests/Infrastructure/ExternalAPITests | Real protocol or representative service integration | Verify response deserialization and failure handling. |
| Angular unit/component tests | Colocated Vitest/TestBed specs for rendering, state, interaction and focused integration | Verify a failed save preserves the form. |
| EndToEndTests | Selected Playwright journeys through the running application | Verify a record can be created and retrieved through the UI. |

System/non-functional and acceptance verification may live in existing projects, separate suites, test plans or manual records according to evidence needed. Do not force them into a unit test project or create empty projects solely to match this tree. The folders `Authentication`, `Records` and `ExternalService` are illustrative, not required features. The existing exception-based architecture remains; no Result pattern tests are introduced.
