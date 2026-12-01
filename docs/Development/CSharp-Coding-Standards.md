# C# Coding Standards

These standards apply to all C# files, including tests.

The goal is readable, explicit, maintainable C# code. Prefer code that a junior developer can follow without guessing what hidden abstractions do.

## Contents

- [Control flow and methods](#control-flow-and-methods): braces, method bodies, signatures, returns and properties.
- [Naming and conditions](#naming-and-conditions): identifiers, booleans, compound conditions and switches.
- [Collections, conversions and data access](#collections-conversions-and-data-access): collection choices, LINQ, converters and readable queries.
- [Documentation and comments](#documentation-and-comments): XML documentation, repository contracts and comments.

## Control flow and methods

### Braces and control flow

Always use braces for control flow, even for one line.

Good:

```csharp
if (record is null)
{
    throw new NotFoundException($"Record with ID {recordId} not found");
}
```

Bad:

```csharp
if (record is null) throw new NotFoundException($"Record with ID {recordId} not found");
```

Bad:

```csharp
if (record is null)
    throw new NotFoundException($"Record with ID {recordId} not found");
```

Use braces for:

- `if`
- `else`
- `else if`
- `for`
- `foreach`
- `while`
- `do`
- `using`
- `lock`
- `switch`

### Methods

Use block-bodied methods.

Good:

```csharp
public string GetDisplayName()
{
    return _displayName;
}
```

Avoid:

```csharp
public string GetDisplayName() => _displayName;
```

Do not use expression-bodied methods, including private helpers. Expression lambdas used as arguments are not method declarations.

### Signatures and calls

Keep method signatures, constructor signatures, parameter lists, argument lists, method calls, and readable method chains on one line. Do not wrap them solely because of character count.

Good:

```csharp
public CreateRecordHandler(IUnitOfWorkFactory unitOfWorkFactory, ILogger<CreateRecordHandler> logger)
{
    _unitOfWorkFactory = unitOfWorkFactory;
    _logger = logger;
}

RecordDetailsData? recordDetails = await unitOfWork.Records.GetByIdAsync(recordId);
```

If a chain becomes logically complex, split it into meaningful statements instead of creating a complicated single-line expression. Use an explicit loop only when declarative operations cannot correctly express the work without side effects or obscuring required behavior.

This rule does not flatten method bodies, object initializers, control-flow blocks, or multiline SQL.

### Local variables and returns

Group related statements and separate logical sections with blank lines. Declare variables early within the relevant scope when doing so improves clarity. Avoid unexplained hardcoded strings and magic numbers.

Assign method calls, converter calls, newly constructed objects, and calculated expressions to explicitly typed, descriptively named local variables before returning them.

Good:

```csharp
Record record = RecordConverter.ToDomain(recordDetailsData);

return record;
```

Good:

```csharp
RecordDetailsData? recordDetails = await unitOfWork.Records.GetByIdAsync(recordId);

return recordDetails;
```

Do not directly return a method call, `await` expression, object construction, or calculation. Returning an existing variable, a simple literal, or `null` directly is acceptable; do not add locals solely for those returns.

### Properties

Prefer explicit properties when the property contains logic or when explicitness improves readability.

Good:

```csharp
public string Name
{
    get { return _name; }
    set { _name = value; }
}
```

Auto-properties are acceptable for simple DTOs, configuration models, request models, and simple state containers.

Acceptable:

```csharp
public string Name { get; set; } = string.Empty;
```

Do not force verbose properties when the property is only data and no clarity is gained.

## Naming and conditions

### Naming

Use descriptive names.

Good:

```csharp
List<EntrySummaryData> allEntrys = await unitOfWork.Entrys.GetAllAsync();
```

Bad:

```csharp
List<EntrySummaryData> list = await unitOfWork.Entrys.GetAllAsync();
```

Avoid names such as:

- `c`
- `x`
- `tmp`
- `data`
- `data1`
- `obj`
- `thing`
- `result` when the result meaning is not obvious
- `list` when the list meaning is not obvious

Prefer slightly long names over unclear names.

Good:

```csharp
int selectedRecordId = request.RecordId;
int numberOfPublishedRecords = publishedRecords.Count;
bool hasUserAcceptedTerms = user.AcceptedTermsDate is not null;
```

### Boolean naming

Name booleans so `true` reads naturally.

Good:

```csharp
bool hasLastUpdatedBy = record.RecordMetadata?.LastUpdatedBy is not null;
bool hasParentRecord = entry.ParentRecordId is not null;
bool isClosed = entry.IsClosed is true;
```

Avoid double negatives.

Bad:

```csharp
bool hasNoParentRecord = entry.ParentRecordId is null;
```

Use `is null` and `is not null` for null checks. Use `is false` when checking a non-nullable boolean for false, rather than `!value`, `value == false`, or `value != true`.

Preserve nullable-boolean behavior: `value is false` does not match `null`, whereas `value != true` does. Do not change semantics merely to restyle a check.

Good:

```csharp
if (canDeleteRecord is false)
{
    throw new BadRequestException("Record cannot be deleted.");
}
```

Avoid:

```csharp
if (!canDeleteRecord)
{
    throw new BadRequestException("Record cannot be deleted.");
}
```

### Compound conditions

When an `if` condition combines two or more conditions, assign the complete condition to a descriptively named boolean first.

Good:

```csharp
bool hasAccessToRecord = record.OwnerId == currentUserId || record.IsPublic;

if (hasAccessToRecord is false)
{
    throw new ForbiddenException("You do not have access to this record.");
}
```

Avoid names such as `condition`, `isConditionMet`, or `checkResult`. The name should explain the business meaning.

Preserve evaluation order, short-circuiting, and execution scope. Do not evaluate an `else if` condition early or move a check outside a guard that makes it safe. Simple conditions need no extra variable.

### Switch statements

Prefer classic `switch` statements when they are clearer.

Good:

```csharp
switch (recordType)
{
    case RecordTypes.Basic:
        string normalizedName = RecordNamingRules.NormalizeName(name);
        return normalizedName;

    case RecordTypes.Versioned:
        string recordName = RecordNamingRules.WithVersion(name, version);
        return recordName;

    default:
        throw new ArgumentOutOfRangeException(nameof(recordType), recordType, "Unsupported record type.");
}
```

A switch expression is acceptable when it is short and clearly more readable.

Acceptable:

```csharp
string statusLabel = status switch
{
    RecordStatus.Draft => "Draft",
    RecordStatus.Published => "Published",
    _ => throw new ArgumentException($"Unknown record status: {status}")
};
```

Do not use switch expressions if they hide complex logic.

## Collections, conversions and data access

### Collection types

Use `List<T>` for collection parameters, return values, properties, and local variables, including in repositories, handlers, converters, and tests.

Use another collection type only when the operation genuinely requires it or a framework/third-party contract mandates it. State the concrete reason; preference for abstraction or read-only interfaces alone is not sufficient. Do not change unrelated existing signatures merely to normalize collection types.

Materialize results before returning; do not expose deferred enumeration across persistence-resource lifetimes.

### Conversions and LINQ

Every object-to-object conversion belongs in the feature's static converter, even when it copies only a few fields. Call converters instead of constructing or populating a different contract inline in a handler, controller, or component.

EF persistence entities are projected or mapped directly to Data objects inside repository methods, not through converters. Ordinary scalar assignments, control-flow parsing, and creating objects from constants or test data are not object-to-object mappings.

Collection transformations also belong inside converters. Use destination-oriented single-object methods and `ToResponseList`, `ToDomainList`, `ToRequestList`, or `ToDataList` for lists. Overloads may differ by source type, not solely by return type.

Prefer `Select` and materialize with `ToList` inside the converter:

Good:

```csharp
public static List<RecordSummaryResponse> ToResponseList(List<RecordSummaryData> records)
{
    List<RecordSummaryResponse> responses = records.Select(ToResponse).ToList();

    return responses;
}
```

The handler calls the list converter rather than performing its own projection:

Good:

```csharp
List<RecordSummaryResponse> responses = RecordConverter.ToResponseList(records);

return responses;
```

Use readable LINQ for pure filtering and projection. Use `foreach` only when declarative operations cannot correctly express the work without side effects or obscuring required behavior. Do not use `Select` or `List<T>.ForEach` merely to disguise imperative side effects. Use EF-translatable LINQ for queries; do not materialize early just to filter in memory.

Preserve item order, duplicates, null behavior, and single evaluation when converting collections. Keep business decisions in Domain, not in converter projections.

### Repository query readability

Keep readable query chains on one line. EF Core operations follow the return-variable rule.

Good:

```csharp
public async Task<int> CountByRecordAsync(int recordId)
{
    int recordNoteCount = await _context.RecordNotes.AsNoTracking().Where(recordNote => recordNote.RecordId == recordId).CountAsync();

    return recordNoteCount;
}
```

For logically complex queries, use meaningful intermediate statements rather than multiline method chains. Do not introduce repository helper methods or shared query builders to shorten an operation.

## Documentation and comments

### XML documentation

Document public contracts, classes, and methods with useful XML documentation. Avoid boilerplate on trivial properties and do not require XML comments on every private member.

Keep XML comments brief and descriptive, using simple language where possible. Explain what the member does and accurately reflect the implementation.

Use `<summary>`, `<param>`, `<returns>`, and `<exception>` where applicable. Use `<remarks>` only for special cases.

#### Repository interfaces and implementations

Define the full XML documentation for repository methods on their interfaces. The interface is the source of truth for the operation's contract, including its inputs, return values, expected missing-data outcomes, and relevant exceptions. Keep this documentation provider-independent and update it when the contract changes.

Corresponding implementation methods may inherit that documentation:

```csharp
/// <inheritdoc />
```

This satisfies the XML documentation requirement for those implementations; do not duplicate `<summary>`, `<param>`, `<returns>`, or `<exception>` solely to document the same contract twice. Add implementation-specific XML documentation only when it provides necessary detail.

#### Other public members

Good:

```csharp
/// <summary>
/// Retrieves records matching the given search criteria.
/// </summary>
/// <param name="request">Search filters for the record query.</param>
/// <returns>Records matching the request.</returns>
public async Task<List<RecordSummaryResponse>> ExecuteAsync(SearchRecordsRequest request)
{
    // Implementation
}
```

Use `<exception>` when a method intentionally throws a known exception.

Good:

```csharp
/// <exception cref="BadRequestException">
/// Thrown when the request is missing.
/// </exception>
```

### Comments

Prefer self-documenting code.

Use inline comments only when the reason is not obvious.

In longer repository methods, short section headings may help group query preparation, parameters, execution, and result mapping. Use them only when they clarify structure; do not comment every obvious statement.

The loop below performs Domain state updates, not object-to-object conversion. Required imperative side effects should not be disguised as LINQ projections.

Good:

```csharp
// Operations include the parent record name, so service renames must cascade.
foreach (Record childRecord in childRecords)
{
    childRecord.RecordName = RecordNamingRules.WithParentName(childRecord.Name, updatedParent.Name);
}
```

Bad:

```csharp
// Loop through records.
foreach (Record childRecord in childRecords)
{
    childRecord.RecordName = RecordNamingRules.WithParentName(childRecord.Name, updatedParent.Name);
}
```

### General rule

When choosing between compact code and readable code, choose readable code.
