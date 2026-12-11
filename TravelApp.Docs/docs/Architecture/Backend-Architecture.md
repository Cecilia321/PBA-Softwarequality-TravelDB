# Backend Architecture

This guide explains how backend features are structured and implemented.

The architecture should be readable, testable, and maintainable. Use Vertical Slice organization combined with Clean Architecture principles throughout the application.

## Layer responsibilities

Combine Clean Architecture with feature-based Vertical Slices. API (ASP.NET Core Web API), Application, Domain and Infrastructure are logical layers, not mandated project names. They may be folders in one project, separate projects or class libraries. Domain depends on no outer layer; Application depends on Domain; Infrastructure implements Application contracts and may reference Domain where necessary; API consumes Application. Only the composition root wires concrete Infrastructure implementations. Angular is a browser client and calls the API over HTTP. Inspect the existing layout and preserve these dependency rules regardless of packaging.

- API: HTTP, authentication/authorization integration, exception filters and transport concerns.
- Application: handlers, orchestrators, feature converters, use-case Request/Response contracts, repository interfaces and Request/Data contracts, Unit of Work contracts. Handlers coordinate use cases rather than own Domain business rules.
- Domain: business models, rules, validators, domain services and business exceptions. No EF Core or transport dependencies.
- Infrastructure: EF Core persistence entities (separate from Domain), mappings, repositories, Unit of Work and factory, technical integrations. Owns query execution, tracking, generated values, resource lifecycle, and native transactions.

Only use provider-independent contracts across the Application boundary. Never expose `DbContext`, `GetDbContext`, `IDbContextFactory`, `IQueryable`, tracked entities, connections, commands, transaction handles, execution strategies or EF-specific behavior. No business logic in repositories, controllers or SQL; database constraints protect persistence integrity.

Use the existing feature structure, preserve unrelated behavior, and do not restructure the solution without an explicitly scoped task.

## Feature organization

Illustrative target layout; preserve existing naming where it satisfies the canonical responsibilities. Do not interpret this example as an inventory of existing files.

```text
Domain/
  Features/Records/
    Models/
    Rules/
Application/
  Features/Records/
    GetRecord/
      GetRecordHandler.cs
      GetRecordResponse.cs
    UpdateRecord/
      UpdateRecordHandler.cs
      UpdateRecordRequest.cs
    Repositories/
      IRecordRepository.cs
      RecordDetailsData.cs
      RecordUpdateRequest.cs
    Converters/
      RecordConverter.cs
  Persistence/
    IUnitOfWork.cs
    IUnitOfWorkFactory.cs
Infrastructure/
  EntityFramework/
    Entities/
    Configurations/
    ApplicationDbContext.cs
  Features/Records/
    RecordRepository.cs
  Persistence/
    UnitOfWork.cs
    UnitOfWorkFactory.cs
API/
  Controllers/
  Program.cs
```

A change to a Record use case begins in its handler. Add or update feature contracts beside the handler or repository interface according to their boundary. Shared response contracts may live in the feature's Responses folder. Register handlers and concrete implementations at the composition root; avoid a global miscellaneous service folder. Keep reusable business rules in Domain, rather than duplicating them across handlers. Run focused tests and review affected callers after changing a contract.

## Handler pattern

One handler represents one use case.

Handler names should describe the use case.

Good names:

```csharp
GetRecordHandler
CreateRecordHandler
UpdateRecordHandler
DeleteEntryHandler
SearchRecordsHandler
```

Each handler exposes exactly one public operation method: `Execute` for synchronous work or `ExecuteAsync` for asynchronous work. Constructors are not operation methods.

Good:

```csharp
public class GetRecordHandler
{
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;

    public GetRecordHandler(IUnitOfWorkFactory unitOfWorkFactory)
    {
        _unitOfWorkFactory = unitOfWorkFactory;
    }

    public async Task<GetRecordResponse> ExecuteAsync(int recordId)
    {
        await using IUnitOfWork unitOfWork = _unitOfWorkFactory.Create();

        RecordDetailsData? recordDetails = await unitOfWork.Records.GetByIdAsync(recordId);

        if (recordDetails is null)
        {
            throw new NotFoundException($"Record with ID {recordId} not found");
        }

        GetRecordResponse response = RecordConverter.ToResponse(recordDetails);

        return response;
    }
}
```

## Handler rules

Handlers should:

- Validate use-case input.
- Load required data through repositories.
- Invoke Domain models and rules for business decisions.
- Use feature converters for every object-to-object and collection conversion, including trivial mappings.
- Coordinate multiple repositories when the use case requires it.
- Explicitly pass data from one repository operation into the next.
- Commit through Unit of Work once when state changes.
- Return the use-case result.

Handlers should usually not:

- Call other handlers.
- Contain HTTP-specific logic.
- Return `ActionResult`.
- Know about UI concerns.
- Contain SQL.
- Know about Entity Framework query types or query materialization.
- Contain large unrelated workflows.

Good:

```csharp
public async Task<List<RecordSummaryResponse>> ExecuteAsync(SearchRecordsRequest request)
{
    RecordSearchCriteriaRequest repositoryRequest = RecordConverter.ToRequest(request);

    await using IUnitOfWork unitOfWork = _unitOfWorkFactory.Create();
    List<RecordSummaryData> records = await unitOfWork.RecordSearch.SearchAsync(repositoryRequest);
    List<RecordSummaryResponse> responses = RecordConverter.ToResponseList(records);

    return responses;
}
```

Avoid handlers that build or materialize queries directly.

Bad:

```csharp
public async Task<List<RecordSummaryResponse>> ExecuteAsync(SearchRecordsRequest request)
{
    IQueryable<Record> query = _context.Records.AsNoTracking();
    query = query.Where(record => record.Type == request.RecordType);

    List<RecordSummaryResponse> records = await query.Select(MapToResponse).ToListAsync();

    return records;
}
```

## Handler-to-handler calls

Avoid handler-to-handler chains.

Bad:

```csharp
public async Task<RecordNote> ExecuteAsync(int recordId)
{
    Record record = await _getRecordHandler.ExecuteAsync(recordId);
    await _updateRecordMetadataHandler.ExecuteAsync(record.RecordMetadata!);
    RecordNote recordNote = await _createRecordNoteHandler.ExecuteAsync(record.Id, Guid.NewGuid(), "Updated record");

    return recordNote;
}
```

This creates a flow that is harder to follow and can create unclear transaction boundaries.

Use an orchestrator when a workflow coordinates multiple use cases.

## Orchestrator pattern

Use an orchestrator one level above handlers when a workflow genuinely coordinates multiple use cases. Keep a single use case in its handler even when it reads or writes several repositories.

Use orchestrators when:

- A workflow spans multiple use cases.
- Coordination cannot remain clear within one focused handler.

Multiple repository calls, multiple steps, or transactional consistency alone do not require an orchestrator. Keep Unit of Work and transaction ownership explicit in either design.

## Input contracts

Count business inputs to handler and repository operations:

| Business inputs | Contract |
| --- | --- |
| 0 | No Request object. |
| 1 or 2 | Pass values directly. |
| 3 or more | Create or reuse a Request object. |

Cancellation tokens do not count. Constructor dependencies do not count.

Name handler Request classes after the handler's use case: `CreateRecordHandler` uses `CreateRecordRequest`. Keep the Request beside its handler. Do not use a `Dto` or `DTO` suffix.

Handler/API/UI input contracts and repository input contracts are separate, even when their fields match. Application owns both contracts. UI and API may consume the handler's Request, while Infrastructure consumes a distinct repository Request defined beside the repository interface. Name repository Requests descriptively and distinguish them from handler Requests.

When an object conversion is needed, the handler calls a feature converter before invoking the repository. Passing one or two scalar values directly is not object conversion. Infrastructure must never reference Presentation.

## Output contracts

Keep repository Data and UI/API-facing Response contracts separate, even when they initially have identical fields. Application owns both; their boundaries must be able to evolve independently.

- No returned data: no Response object.
- A single scalar value: return its type directly.
- An object returned to UI/API consumers: create or reuse a meaningful Response contract, never a repository Data object or generic DTO-named contract.
- A list-only result: return `List<RecordSummaryResponse>` or the corresponding scalar list directly. Do not create a Response wrapper containing only that list.
- A result combining a list with pagination, totals, or other necessary information: use a use-case Response.
- Internal-only handlers may use Domain models or Application contracts where appropriate; do not expose them through UI/API-facing contracts.

Name whole-use-case Responses after the handler: `CreateRecordHandler` uses `CreateRecordResponse`, located beside the handler. Reusable result items may instead use content-based names such as `RecordSummaryResponse` or `EntrySummaryResponse`; keep genuinely shared Responses in the feature's Application-owned `Responses` folder.

Do not use a `Dto` or `DTO` suffix for new or changed boundary contracts. Reuse a suitable existing Response within the same boundary, not a repository Data class merely because its fields match. Prefer a meaningful named result over an unreadable tuple.

Update the affected handler, converters, and UI/API callers together. Do not globally rename shared legacy DTOs in unrelated workflows; stop for approval when preserving the affected chain would require a wider change.

Domain models may be used by Application handlers, but must not be exposed as API responses. Database-specific objects must never escape through handler results.

Repository results follow these rules:

| Returned data | Contract |
| --- | --- |
| None | No result Data object. |
| One property | Return the relevant scalar directly. |
| Two or more properties | Create or reuse a provider-independent Data object. |

Use descriptive content-based names such as `RecordDetailsData`, `RecordNoteSummaryData`, or `RecordMetadataData`. Keep these classes beside repository interfaces within the owning feature, outside Infrastructure. Reuse an existing Data class when the required structure matches; do not create one per repository method.

Repository Data objects are Application-owned output contracts. They describe the data Application expects from persistence, independently of the database schema, provider, or implementation.

Repository collections use `List<T>` of scalars or Data objects. Use `List<T>` for all collection contracts and implementations unless another type is necessary for the operation or required by an external contract; explain the exception. The number of collection items is not the number of returned fields.

## Feature converters

Every object-to-object conversion belongs in static converter classes inside the owning feature's `Converters` folder, including trivial mappings and transformations of a few fields.

- Use descriptive names ending in `Converter`, such as `RecordConverter`.
- Name methods for their destination: `ToDomain`, `ToResponse`, `ToRequest`, `ToData`, or `ToEnum`.
- Name collection converters `ToDomainList`, `ToResponseList`, `ToRequestList`, or `ToDataList`, taking and returning `List<T>` unless an exception is necessary.
- Overloads for different source types are acceptable; return type alone cannot distinguish overloads.
- Handlers call converters for both single objects and lists; do not perform inline projections or manual mapping loops in handlers, controllers, or components.
- Converters perform mapping, not business rules or database operations.
- Prefer `Select` inside collection converters and materialize with `ToList`; reserve `foreach` for work that declarative operations cannot correctly express without side effects or obscuring required behavior.
- Ordinary scalar assignments and non-mapping operations are not object-to-object conversion.
- Repository methods never call converters; persistence-entity-to-Data projection stays directly inside the operation.

Boundary separation requires Data-to-Response and separate input-contract conversions even when fields match. Do not add a list-only wrapper or duplicate an already suitable Response within the same boundary.

## End-to-end changes

Before changing a contract or persistence implementation, inspect the affected repository interface and method, callers, handlers, API actions, Angular components, contracts, converters, and Unit of Work behavior.

Preserve relationship handling, generated values, commit timing, and behavior through explicit provider-independent contracts; keep EF tracking inside Infrastructure. Keep changes limited to the affected use case and preserve unrelated repository methods.

## Business logic location

Business models and business rules belong in Domain. Application handlers and orchestrators may use them, validate use-case input, coordinate operations, and map results, but must not relocate Domain rules into workflow code.

Business logic does not belong in:

- controllers
- repositories
- DbContext
- SQL scripts
- Angular components

## Critical review rule

Check for dependency violations, handler chains, business logic in repositories or controllers, inappropriate shared contracts, needless wrappers, missing converters, non-List collections without justification, exposed persistence entities or queries, private repository helpers, hidden commits, premature generated IDs, parallel context use, unsafe replay, catch-all handling and unclear names. Point out risks and propose a clearer alternative. Review affected callers, contracts, mappings and tests before implementation; do not change unrelated methods.
