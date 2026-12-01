# API and Error Handling

## API layer

Controllers and endpoints should call one handler for the use case.

Angular components consume OpenAPI-generated clients and contracts. The API calls a handler or orchestrator; browser code never invokes .NET handlers directly or accesses repositories. Server-side authorization is authoritative.

Use OpenAPI JSON as the authoritative HTTP specification and Scalar for interactive API documentation. Keep endpoint metadata accurate: stable operation IDs, request/response schemas, nullability, serialization, status codes (including documented error bodies), authentication and authorization requirements. Describe actual responses with appropriate ASP.NET metadata such as `ProducesResponseType` where needed. Review breaking changes and regenerate the Angular clients through the [frontend update workflow](../Development/Angular-Architecture-and-Development.md). Never expose Domain or persistence entities merely to simplify generation.

For ASP.NET Core's built-in OpenAPI support, register `AddOpenApi` and expose the appropriate `MapOpenApi` document endpoint. Scalar (`Scalar.AspNetCore`) renders that document through `MapScalarApiReference`. A minimal development-only setup is illustrated below; adapt to the existing hosting and document configuration, and authorize any non-development access explicitly.

```csharp
// In the existing API composition root (illustrative).
// using Scalar.AspNetCore;
builder.Services.AddOpenApi();

// After building the app:
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
```

The built-in default JSON path is `/openapi/v1.json` for the default document; verify the actual configured path and document version rather than assuming it. The frontend script must consume JSON, not Scalar's UI. Keep specification access appropriately restricted and avoid leaking secrets in examples or security metadata. See [ASP.NET Core OpenAPI generation](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/aspnetcore-openapi?view=aspnetcore-10.0) and [Scalar integration](https://scalar.com/products/api-references/integrations/aspnetcore/integration).

Keep UI/API-facing outputs separate from repository Data contracts. Return scalars, Response objects, or `List<T>` of those results, not Domain entities, repository Data, or generic DTO-named objects. Identical fields do not justify sharing a repository contract across this boundary.

Good:

```csharp
[HttpPost]
[ProducesResponseType(typeof(List<RecordSummaryResponse>), StatusCodes.Status200OK)]
public async Task<IActionResult> SearchRecords([FromServices] SearchRecordsHandler handler, [FromBody] SearchRecordsRequest request)
{
    List<RecordSummaryResponse> records = await handler.ExecuteAsync(request);
    IActionResult response = Ok(records);

    return response;
}
```

Avoid controllers that contain business logic.

Bad:

```csharp
[HttpGet("{recordId:int}")]
public async Task<IActionResult> GetById(int recordId)
{
    Record? record = await _context.Records.FindAsync(recordId);

    if (record is null)
    {
        return NotFound();
    }

    return Ok(record);
}
```

The controller should be thin. Input validation belongs in the handler/domain layer, and business rules remain in Domain.

The application uses exception-based business error handling. Do not introduce `Result<T>` as an application error pattern. Domain and Application are the only layers that originate application/business exceptions. Infrastructure may throw technical exceptions, not decide that a failure is a business error. API translates errors and Angular displays them without originating application exceptions. A missing repository record returns null; empty lists are valid results; write staging can report whether a target exists. Technical errors must not be hidden behind success defaults.

## Exceptions

Use custom exceptions for domain-specific errors. Only Application or Domain may throw application exceptions. Infrastructure, API and Angular must not originate them. Technical failures may originate in any layer; propagate or narrowly translate them without leaking provider-specific types into Application contracts.

Good examples:

```csharp
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}

public class BadRequestException : Exception
{
    public BadRequestException(string message) : base(message)
    {
    }
}

public class ConflictException : Exception
{
    public ConflictException(string message) : base(message)
    {
    }
}
```

Exception messages should be short, clear, and include relevant values.

Good:

```csharp
throw new NotFoundException($"Record with ID {recordId} not found");
```

Bad:

```csharp
throw new Exception("Something went wrong.");
```

## Backend exception handling

Do not catch exceptions in backend code unless required by business logic or narrowly scoped Infrastructure rollback, cleanup, or classified transient-retry handling. Propagate final failures and preserve the original error if cleanup also fails; do not classify every exception as retryable.

Bad:

```csharp
try
{
    await unitOfWork.CommitAsync();
}
catch (Exception)
{
    return false;
}
```

Let exceptions bubble to the API exception filter.

Use the exception filter to translate known exceptions into HTTP responses.

Good:

```csharp
public void OnException(ExceptionContext context)
{
    switch (context.Exception)
    {
        case NotFoundException notFoundException:
            context.Result = Error(StatusCodes.Status404NotFound, notFoundException.Message);
            break;

        case BadRequestException badRequestException:
            context.Result = Error(StatusCodes.Status400BadRequest, badRequestException.Message);
            break;

        case ConflictException conflictException:
            context.Result = Error(StatusCodes.Status409Conflict, conflictException.Message);
            break;

        default:
            _logger.LogError(context.Exception, "Unhandled exception.");
            context.Result = Error(StatusCodes.Status500InternalServerError, "Unexpected error.");
            break;
    }

    context.ExceptionHandled = true;
}
```


## Database constraint and concurrency failures

A pre-check does not guarantee uniqueness under concurrency. Keep database constraints as final integrity guards. Infrastructure may classify known provider failures into documented provider-independent technical exceptions (e.g. a specific unique constraint conflict); do not expose SQL exception types to Application contracts. Application interprets the specific failure according to the use case and throws a application exception when appropriate. Unknown failures propagate; never map every database exception to HTTP 409. Do not retry business errors, swallow cancellation or expose stack traces to the user.

## Frontend error presentation

API `ApplicationExceptionFilter` maps known errors to appropriate status codes (404 not found, 400 invalid input, 409 conflict; preserve configured authentication and authorization), logs unexpected failures once and returns a generic 500 message. Angular handles expected HTTP errors locally and displays safe messages; unexpected errors receive generic feedback. Global ErrorHandler is a last resort, not normal HTTP error handling. Use a documented JSON error contract (prefer ProblemDetails for new APIs), describe it in OpenAPI and use generated error contracts when available; keep only presentation-specific error state locally, map validation fields and trace identifiers safely, and never expose server exception objects. Avoid logging the same exception in every layer. Follow [Logging and Diagnostics](../Operations/Logging-and-Diagnostics.md).
