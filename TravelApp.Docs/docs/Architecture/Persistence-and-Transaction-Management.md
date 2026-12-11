# Persistence and Transaction Management

## Scope and ownership

The application uses EF Core over MSSQL/Azure SQL. The Application defines `IUnitOfWorkFactory`, `IUnitOfWork` and feature repository contracts. Infrastructure creates a `ApplicationDbContext` through `IDbContextFactory`, constructs repositories using that context, owns tracking and disposal, and performs the actual save. Repositories prepare changes; `CommitAsync` commits the logical operation. Domain models and EF persistence entities are separate. No application-facing `GetDbContext`, `IQueryable`, provider transaction handles, change tracking, temporary keys or persistence entities. Do not introduce a custom transaction engine.

```mermaid
flowchart TD
  H[Handler] --> F[IUnitOfWorkFactory.Create]
  F --> U[IUnitOfWork]
  U --> A[Record repository: stage]
  U --> B[RecordNote repository: stage]
  A --> C[Shared EF Core DbContext]
  B --> C
  U -->|CommitAsync| C
  C -->|Native SaveChangesAsync| DB[(Azure SQL)]
```

## Ordinary operations

- Read-only: create scope, query materialized Data/scalars, dispose; no commit.
- Writes: validate through Domain/Application, stage all related changes, commit exactly once on success, then return the result. Dispose on all paths. Do not commit in `finally` or on a validation exception.
- A context is not thread-safe. Do not use `Task.WhenAll` on shared repositories; independent UI loads get separate scopes. Keep context lifetime within one logical operation, never across requests or user interactions.

Illustrative contracts and handler sequence (names must be checked against actual code):

```csharp
public interface IUnitOfWork : IAsyncDisposable
{
    IRecordRepository Records { get; }
    IRecordNoteRepository RecordNotes { get; }
    Task CommitAsync();
}
```

```csharp
public async Task ExecuteAsync(UpdateRecordNameRequest request)
{
    await using IUnitOfWork unitOfWork = _unitOfWorkFactory.Create();

    // Domain validation occurs before staging; example assumes validation completed here.
    bool wasRecordFound = await unitOfWork.Records.UpdateNameAsync(request.RecordId, request.RecordName);

    if (wasRecordFound is false)
    {
        throw new NotFoundException($"Record with ID {request.RecordId} not found");
    }

    await unitOfWork.RecordNotes.AddAsync(request.RecordId, "Record updated");
    await unitOfWork.CommitAsync();
}
```

Infrastructure's ordinary implementation can simply await `_context.SaveChangesAsync()` in `CommitAsync`, with appropriate disposal and narrow technical error translation.

```csharp
/// <inheritdoc />
public async Task CommitAsync()
{
    await _context.SaveChangesAsync();
}
```

The Unit of Work owns context disposal and repository composition. A failed commit invalidates that scope; dispose it instead of attempting to continue with potentially inconsistent state. EF automatically groups the writes in a single save on a transaction-capable provider. The contract returns no EF state-entry count. One commit does not include unrelated scopes. A repository method must not claim that staged writes have already persisted; queries before commit generally reflect database state, not staged additions.

## Generated database values

SQL identity IDs are not authoritative until successful persistence. Do not return `entity.Id` from a staged insert and hope tracking updates a value the caller can see; never expose tracked entities or mutable Data as tracking proxies. Prefer staging related entities as an entity graph within Infrastructure so EF handles key propagation during the same save.

Where the caller needs the generated ID after commit, define an explicit business-oriented result contract. One possible design (proposed, not existing application API) is a feature-specific opaque creation receipt returned at staging, and `GetCreatedRecordId(receipt)` on the same Unit of Work's record repository after successful commit. The receipt is a provider-independent immutable scalar/correlation identifier (e.g. a Guid distinct from the database key); the Infrastructure implementation keeps its internal association with the staged entity and resolves its ID after commit. Reading a receipt before commit, after failure or from a different scope must fail with a documented technical contract error. The handler obtains an ordinary integer only after commit; it never observes temporary values or EF tracking. No general receipt framework is necessary unless real use cases require it. A feature-specific combined persistence operation can instead stage related records with one graph. Application-generated identifiers are another option only if the actual schema and business contract support them; do not change the existing identity strategy implicitly.

Illustrative flow:

```csharp
Guid creationReceipt = await unitOfWork.Records.StageCreateAsync(repositoryRequest);
await unitOfWork.CommitAsync();
int createdRecordId = unitOfWork.Records.GetCreatedRecordId(creationReceipt);

return createdRecordId;
```

The generated-ID approach is a recommended contract option to validate in the first relevant application use case, not a claim that these methods exist.

## When explicit transactions are necessary

| Situation | Policy |
| --- | --- |
| Single ordinary read | No explicit transaction |
| Related changes in one save | Native automatic atomicity |
| Multiple saves must succeed together | Explicit native EF transaction |
| Immediate commands plus tracked writes | Explicit transaction if required for atomicity; avoid stale tracked state |
| Multiple reads need a stable snapshot | Appropriate isolation selected in Infrastructure |
| Independent handler calls | Not automatically atomic |
| SQL plus another store or external API | Separate future consistency design; out of scope |

Prefer native persistence-provider functionality. Do not introduce explicit transactions when a single persistence operation already guarantees the required atomicity. When explicit transactions are necessary, their implementation belongs exclusively in Infrastructure.

For exceptional needs, define an operation-specific provider-independent boundary before coding. A self-contained storage operation may stage a plan that Infrastructure executes during `CommitAsync`, or a specialized Infrastructure implementation may coordinate required native saves as one logical operation. Do not commit inside normal repository methods or move business rules into persistence merely to achieve atomicity. If the use case needs Application decisions between multiple writes/reads, design the necessary contract and orchestration explicitly with approval; do not pretend `CommitAsync` alone can guarantee atomicity across those steps. Do not expose EF transaction APIs. Keep native transaction lifetimes short, roll back on failure, dispose failed context state, and test rollback. No generic callback transaction engine is prescribed.

## Native resilience

Use EF Core native execution strategies when configured. With an explicit transaction and retrying strategy, the entire transaction must be the retry unit. Recreate resources when needed, avoid independent retries inside a transaction, and do not replay operations with external side effects or non-idempotent inserts unless safety is established. An uncertain commit is not proof of rollback; do not return success or retry blindly. Preserve the original failure. See [Microsoft EF Core transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions) and [connection resiliency](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency).

## EF Core query and mapping standards

## Query readability

Simple repository queries may stay on one line if readable.

Good:

```csharp
public async Task<int> CountByRecordAsync(int recordId)
{
    int recordNoteCount = await _context.RecordNotes.AsNoTracking().Where(recordNote => recordNote.RecordId == recordId).CountAsync();

    return recordNoteCount;
}
```

Split logically complex queries into meaningful statements instead of multiline chains or shared query builders.

Good:

```csharp
public async Task<List<RecordSummaryData>> GetRecordsWithRecordNotesAsync()
{
    IQueryable<Record> recordsWithRecordNotes = _context.Records.AsNoTracking().Where(record => record.RecordNotes.Any());
    List<RecordSummaryData> records = await recordsWithRecordNotes.Select(record => new RecordSummaryData { RecordId = record.Id, RecordName = record.RecordName }).ToListAsync();

    return records;
}
```

Use explicit types for intermediate queries and materialized results. Never expose a query through a repository contract.

## DbContext

DbContext should focus on persistence mapping.

Do not put business workflows in DbContext.

Good:

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
}
```

Prefer separate configuration classes when mappings become large.

Good:

```csharp
public class RecordConfiguration : IEntityTypeConfiguration<Record>
{
    public void Configure(EntityTypeBuilder<Record> builder)
    {
        builder.ToTable("Record");

        builder.HasKey(record => record.Id);

        builder.Property(record => record.RecordName)
            .IsRequired()
            .HasMaxLength(200);
    }
}
```


Read-only projections should fetch only required columns; use `AsNoTracking` when suitable. Materialize in repositories, avoid N+1 queries and lazy loading, and justify `Include`/split queries with the shape and measurements. Track mutations inside Infrastructure and use a fresh scope for each logical operation. `ExecuteUpdateAsync` and `ExecuteDeleteAsync` execute immediately and bypass change tracking; do not use them in ordinary staged writes. SQL owns schema; see [Database Change Flow](../Database/Database-Change-Management.md). For SQL constraints and table conventions see [SQL and Schema Standards](../Database/SQL-and-Schema-Standards.md).

## Repository and Unit of Work contracts

## Repositories

Repositories are data access only. Each method is self-contained: query, explicitly supplied write values, or remove data. Query composition, materialization, mapping to Data/scalars and EF tracking stay inside Infrastructure. Do not use private repository helpers, repository-method chaining, cross-repository calls, shared query builders or external result mapping. Shared Infrastructure resource lifecycle is allowed, not shared repository queries or mappings. Do not accept or return Domain models or persistence entities. Keep filter metadata provider-independent.

- For reads return materialized Data/scalars, or `null` for a missing single record and an empty list for no matches.
- For writes prepare changes in the shared context without saving. Use meaningful return values such as `bool` for whether an existing target was found and staged; do not claim database rows were affected before commit.
- Repositories do not throw application/business exceptions. They propagate technical failures, optionally translating known provider failures to provider-independent technical exceptions where required by the contract.
- Define XML documentation on repository interfaces; implementations may use `/// <inheritdoc />`.

```csharp
public interface IRecordRepository
{
    /// <summary>Retrieves details for the requested record.</summary>
    /// <param name="recordId">The record ID.</param>
    /// <returns>The record details, or null if not found.</returns>
    Task<RecordDetailsData?> GetByIdAsync(int recordId);

    /// <summary>Stages a new name for an existing record.</summary>
    /// <param name="recordId">The record ID.</param>
    /// <param name="recordName">The new record name.</param>
    /// <returns>True if the record was found and the change staged; otherwise false.</returns>
    Task<bool> UpdateNameAsync(int recordId, string recordName);
}
```

```csharp
/// <inheritdoc />
public async Task<RecordDetailsData?> GetByIdAsync(int recordId)
{
    RecordDetailsData? recordDetails = await _context.Records.AsNoTracking().Where(record => record.Id == recordId).Select(record => new RecordDetailsData { RecordId = record.Id, RecordName = record.RecordName }).FirstOrDefaultAsync();

    return recordDetails;
}

/// <inheritdoc />
public async Task<bool> UpdateNameAsync(int recordId, string recordName)
{
    RecordEntity? record = await _context.Records.FirstOrDefaultAsync(record => record.Id == recordId);

    if (record is null)
    {
        return false;
    }

    record.RecordName = recordName;

    return true;
}
```

These are illustrative target contracts; inspect actual application entity names, key types and mappings before implementation.

## Unit of Work

Use `IUnitOfWorkFactory.Create()` to create one async-disposable Unit of Work per logical operation. Its repositories share one Infrastructure-owned context created by `IDbContextFactory<ApplicationDbContext>`. Repositories stage writes; only `IUnitOfWork.CommitAsync()` persists the ordinary unit of work. Read-only operations do not commit. Never call `SaveChangesAsync` from a handler or ordinary repository. No public `GetDbContext` or resource escape hatch.

```csharp
public interface IUnitOfWork : IAsyncDisposable
{
    IRecordRepository Records { get; }
    IRecordNoteRepository RecordNotes { get; }
    Task CommitAsync();
}
```

Keep the context short-lived, use its repositories sequentially, and dispose even on exceptions. Never share it across concurrent HTTP requests. Do not independently commit repositories involved in one atomic operation. Use a single commit for related changes (e.g., a record change and its recordNote). A failed business validation or technical failure must not result in a commit. Do not hide persistence failures as success.

### Generated values and exceptional persistence operations

A staged insert cannot return a database-generated integer ID before successful persistence. For use cases that need an ID, define an explicit provider-independent outcome contract; do not return a tracked entity, mutable output DTO, temporary key, or expect a handler to observe tracking side effects. Prefer staging related entity graphs in Infrastructure and one final commit. A proposed implementation for a create operation requiring its generated ID is an operation-specific pending receipt and a documented post-commit lookup/result method on the same Unit of Work (see persistence guide). Do not add a generic result registry unless a concrete use case needs it. If multiple saves, immediate commands, or consistent reads are necessary, design a use-case-specific Infrastructure-owned execution boundary before implementing; do not expose transaction handles or recreate a generic transaction engine. Application still owns business decisions; the persistence boundary only coordinates storage mechanics. Never assume multiple handler commits are atomic.

### Transactions and retries

Prefer native provider functionality. Do not introduce explicit transactions when a single persistence operation already guarantees the required atomicity. Explicit transaction implementation belongs exclusively in Infrastructure. Use native EF Core transactions for multiple saves or immediate commands requiring atomicity; use appropriate isolation only when a consistent read snapshot is required. Use native execution strategies with safe replay; avoid blindly repeating non-idempotent writes or uncertain commits. Keep transactions short and recreate failed resources when retrying requires it. No cross-database or external-service consistency framework is in scope.

See Persistence and Transaction Management.
