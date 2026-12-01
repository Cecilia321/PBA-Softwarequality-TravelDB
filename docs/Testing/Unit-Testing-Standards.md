# Unit Testing Standards

These instructions apply to test files.

These standards describe test design and implementation.

The goal is to generate high-quality, maintainable tests that protect important behavior from regressions.

Tests should answer:
>"Does this code do what I expect it to do?"

Tests are a stability tool. Do not chase 100% coverage for its own sake.

Follow the [C# style](../Development/CSharp-Coding-Standards.md) and [backend contracts](../Architecture/Backend-Architecture.md) in test code and examples. Mock repositories with provider-independent Data objects or scalars, never Domain entities. Test Domain models directly when protecting business rules.

Keep repository inputs/Data separate from handler Requests and UI/API-facing Responses in test fixtures too. In C# use `List<T>` unless another collection type is necessary or externally mandated. Production object and collection mapping belongs in converters; test-data construction is not object conversion.

## Test generation workflow

Before writing test code, establish a documented test basis and case, then identify the test goal. Follow [Requirements and Test Analysis](Requirements-and-Test-Analysis.md) as the canonical analysis workflow. This applies also when a task starts in production code or a defect is discovered during implementation.

1. Locate SRS, User Stories, Acceptance Criteria, functional/non-functional requirements or relevant technical specifications.
2. Review statically: resolve conflicting, ambiguous, missing or untestable requirements and record open decisions. Do not derive authoritative expected behavior from current code alone.
3. Assess affected product risks, priority, mitigation and required evidence.
4. Derive primary black-box cases (EP, BVA, decision tables, state transitions, use cases as appropriate), including relevant positive, negative and edge cases.
5. Select appropriate test levels (unit, component, integration, system, E2E, acceptance); cases may span levels when each verifies distinct evidence.
6. Supplement with white-box statement/decision/branch coverage or justified MC/DC, and experience-based error guessing, exploratory or checklist testing as relevant.
7. Integrate regression, reviews, static analysis, continuous testing and CI.

For **any new or changed requirement**, including one discovered while programming, apply the lifecycle and update affected artifacts before implementing its tests. Record the case and expected outcome in the black-box or other relevant analysis document before writing the test; link the requirement/technical contract, applicable product risk, case ID, selected level and eventual implementation or manual evidence. Reuse existing cases; do not require artificial business requirements for technical tests. Resolve material uncertainties with the responsible decision-maker, or report them as pending rather than encoding guesses. Keep documentation proportionate and justify significant exclusions. Consider V-model, Test Pyramid, Agile Testing Quadrants, shift-left and verification/validation when planning; no fixed ratio or mandatory use of all techniques/levels.

The goal describes the approved behavior being protected; it does not replace its documented test basis.

The test goal should explain the behavior being protected.

Good test goal:

```text
Test goal:
Verify that WithVersion replaces an existing version suffix when a new version is provided, so record names never end with duplicate versions.
```

When relevant, state the hypothesis before writing the test.

Good hypothesis:

```text
Hypothesis:
If the record name ends with a valid version token and a new version is provided, the old version should be removed before the new version is appended.
```

After writing or suggesting the test, briefly check whether the test verifies the hypothesis.

Good hypothesis check:

```text
Hypothesis check:
The test passes only if the old suffix is removed and the final name contains exactly one version suffix.
```

Do not put long test-goal explanations inside every test method unless explicitly asked.

Prefer explaining the goal in the assistant response before the code.

Inside code, keep comments limited to Arrange, Act, Assert and short comments for non-obvious setup.

## Frameworks

Use:

- xUnit v3 for backend tests.
- FluentAssertions for readable assertions.
- Angular TestBed and Vitest for frontend tests.
- Playwright with xUnit v3 for selected browser end-to-end tests.
- Moq or similar mocking libraries when mocking is useful.

When mocking database access, external APIs, file systems, email senders, time providers, or other infrastructure, include a short note about which NuGet package is needed and why.

Example NuGet note:

```text
NuGet note:
Install Moq if the test project does not already reference it. It is used to mock IUnitOfWorkFactory, IUnitOfWork, and repository interfaces so the handler can be tested without a real database.
```

## Test structure

Use Arrange, Act, Assert.

Good:

```csharp
[Fact]
public async Task ExecuteAsync_WhenRecordExists_ShouldReturnRecord()
{
    // Arrange
    int recordId = 42;
    RecordDetailsData existingRecordData = new RecordDetailsData
    {
        RecordId = recordId,
        RecordName = "ExampleRecord"
    };

    Mock<IRecordRepository> recordRepositoryMock = new Mock<IRecordRepository>();
    recordRepositoryMock.Setup(repository => repository.GetByIdAsync(recordId)).ReturnsAsync(existingRecordData);

    Mock<IUnitOfWork> unitOfWorkMock = new Mock<IUnitOfWork>();
    unitOfWorkMock.Setup(unitOfWork => unitOfWork.Records).Returns(recordRepositoryMock.Object);

    Mock<IUnitOfWorkFactory> unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();
    unitOfWorkFactoryMock.Setup(factory => factory.Create()).Returns(unitOfWorkMock.Object);

    GetRecordHandler handler = new GetRecordHandler(unitOfWorkFactoryMock.Object);

    // Act
    GetRecordResponse actualRecord = await handler.ExecuteAsync(recordId);

    // Assert
    actualRecord.RecordName.Should().Be("ExampleRecord");
}
```

Always include clear Arrange, Act, and Assert sections when the test has meaningful setup.

For very small pure function tests, Arrange may be empty, but keep the structure readable.

Good:

```csharp
[Theory]
[InlineData("ExampleRecord", "v1", "ExampleRecord-v1")]
[InlineData("ExampleRecord-v1", "v2", "ExampleRecord-v2")]
public void WithVersion_WhenVersionIsProvided_ShouldReturnNameWithSingleVersion(string recordName, string recordVersion, string expectedRecordName)
{
    // Arrange

    // Act
    string actualRecordName = RecordNamingRules.WithVersion(recordName, recordVersion);

    // Assert
    actualRecordName.Should().Be(expectedRecordName);
}
```

## Naming convention

Use DAMP (Descriptive And Meaningful Phrases) and the mandatory format `Subject_WhenCondition_ShouldExpectedBehavior`. Subject identifies the actual method, constructor, property, component behavior, or validation. Do not use generic `Test1`, `ShouldWork`, or alternative naming formats.

Examples: `ExecuteAsync_WhenRecordExists_ShouldReturnRecord`, `WithVersion_WhenVersionIsProvided_ShouldReplaceVersionSuffix`, `Constructor_WhenNameIsMissing_ShouldThrowArgumentException`, `RecordName_WhenAssignedInvalidValue_ShouldRejectValue`.

Use `SubjectTests` for test classes, e.g. `RecordValidationTests`, `GetRecordHandlerTests`, `RecordNamingRulesTests`, `RecordNoteListTests`. Use descriptive variable names for inputs, expected and actual results, mocks, and delegates.

## Single logical assertion

Prefer one logical assertion per test.

Good:

```csharp
actualRecord.RecordName.Should().Be("ExampleRecord");
```

Multiple property checks are acceptable when they verify one logical outcome or one object state.

Good:

```csharp
actualRecord.Should().BeEquivalentTo(new GetRecordResponse
{
    RecordId = recordId,
    RecordName = "ExampleRecord"
});
```

FluentAssertions chains count as one logical assertion when they verify one outcome.

Good:

```csharp
await executeHandler.Should().ThrowAsync<NotFoundException>().WithMessage($"Record with ID {recordId} not found");
```

Avoid testing unrelated outcomes in one test.

Bad:

```csharp
actualRecord.RecordName.Should().Be("ExampleRecord");
emailSenderMock.Verify(sender => sender.SendAsync(It.IsAny<Email>()), Times.Once);
auditLogMock.Verify(logger => logger.WriteAsync(It.IsAny<string>()), Times.Once);
```

Split unrelated outcomes into separate tests.

## Scenarios to cover

Consider the following meaningful scenarios; prioritize by documented requirements and product risk, not a fixed ordering:

1. Business logic and domain rules.
2. Edge cases.
3. Happy paths.
4. Unhappy paths.
5. Validation failures.
6. Exception behavior.
7. Important state changes.
8. Mapping logic when mapping has real behavior.

For each feature or method with real logic, consider:

- success scenarios
- failure scenarios
- edge cases
- null input
- empty collections
- boundary values
- min/max values
- invalid enum values
- duplicate values
- missing related data
- external dependency failure

Do not generate a huge test suite blindly. Pick tests that protect important behavior.

## What to test

Good test targets:

- handlers
- domain rules
- factories with logic
- validators
- orchestrators
- parsing logic
- naming rules
- permission logic
- calculations
- business state transitions
- Angular components with conditional rendering or user interaction

Examples:

```text
RecordNamingRules.WithVersion
RecordFactory.CreateRecord
UpdateRecordHandler.ExecuteAsync
JsonFileParser.DeserializeFile
RecordList component rendering
```

## What not to test

Do not generate low-value unit tests for:

- simple auto-properties
- framework behavior
- Entity Framework internals
- ASP.NET routing internals
- simple pass-through methods without logic
- third-party library behavior
- code that only delegates without adding behavior

Bad:

```csharp
[Fact]
public void Name_WhenSet_ShouldReturnSameValue()
{
    // Arrange
    Record record = new Record();

    // Act
    record.RecordName = "Test";

    // Assert
    record.RecordName.Should().Be("Test");
}
```

This test does not protect meaningful behavior. A seemingly simple endpoint or repository may still require integration evidence for real routing, serialization, authorization, constraints, mapping or persistence contracts; do not confuse testing framework internals with testing application configuration and integration.

## Data-driven tests

Use `[Theory]` with `[InlineData]` when testing the same behavior with multiple inputs. Do not use `[MemberData]`.

Use `[InlineData]` for small simple cases. Do not use `[MemberData]`.

Good:

```csharp
[Theory]
[InlineData("ExampleRecord-v1", "v2", "ExampleRecord-v2")]
[InlineData("ExampleRecord-1.0", "2.0", "ExampleRecord-2.0")]
[InlineData("ExampleRecord-Prod", "v2", "ExampleRecord-Prod-v2")]
public void WithVersion_WhenVersionIsProvided_ShouldReplaceOnlyVersionSuffix(string recordName, string recordVersion, string expectedRecordName)
{
    // Arrange

    // Act
    string actualRecordName = RecordNamingRules.WithVersion(recordName, recordVersion);

    // Assert
    actualRecordName.Should().Be(expectedRecordName);
}
```

Do not use theories if each case needs different setup, different expected behavior, or different assertions. Separate facts are clearer in that case.

## Exception tests

Use FluentAssertions exception syntax.

Good:

```csharp
[Fact]
public async Task ExecuteAsync_WhenRecordDoesNotExist_ShouldThrowNotFoundException()
{
    // Arrange
    int recordId = 42;

    Mock<IRecordRepository> recordRepositoryMock = new Mock<IRecordRepository>();
    recordRepositoryMock.Setup(repository => repository.GetByIdAsync(recordId)).ReturnsAsync((RecordDetailsData?)null);

    Mock<IUnitOfWork> unitOfWorkMock = new Mock<IUnitOfWork>();
    unitOfWorkMock.Setup(unitOfWork => unitOfWork.Records).Returns(recordRepositoryMock.Object);

    Mock<IUnitOfWorkFactory> unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();
    unitOfWorkFactoryMock.Setup(factory => factory.Create()).Returns(unitOfWorkMock.Object);

    GetRecordHandler handler = new GetRecordHandler(unitOfWorkFactoryMock.Object);

    // Act
    Func<Task> executeHandler = async () => await handler.ExecuteAsync(recordId);

    // Assert
    await executeHandler.Should().ThrowAsync<NotFoundException>().WithMessage($"Record with ID {recordId} not found");
}
```

For synchronous methods:

```csharp
[Fact]
public void NormalizeName_WhenNameIsMissing_ShouldThrowArgumentException()
{
    // Arrange
    string normalizedName = "";

    // Act
    Action invokeNamingRule = () => RecordNamingRules.NormalizeName(applicationName);

    // Assert
    invokeNamingRule.Should().Throw<ArgumentException>().WithMessage("Application name is required.*");
}
```



## Mocking

When a test double is justified, candidates include external boundaries:

- repositories
- Unit of Work
- API clients
- file system
- email sender
- external services
- time provider if time affects behavior
- queues
- HTTP clients
- Azure services

Do not mock the class being tested.

Good:

```csharp
Mock<IUnitOfWorkFactory> unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();
```

Bad:

```csharp
Mock<GetRecordHandler> handlerMock = new Mock<GetRecordHandler>();
```

Prefer testing the real handler with the appropriate real deterministic collaborators and substituted volatile/shared dependencies.

### Unit testing approaches and dependency choice

The unit is a meaningful behavior, not necessarily one class. Choose the test isolation boundary deliberately. Classical/Detroit (classicist) testing generally isolates tests from one another and uses real deterministic, private in-memory collaborators (sociable tests). London/Mockist testing generally isolates the subject from collaborators with doubles (solitary tests). The latter can improve fault localization and control interaction contracts, but excessive mocking couples tests to implementation and increases maintenance. Prefer real pure Domain rules and converters when they add no volatile dependency; choose solitary tests where boundary behavior, failure injection or isolation warrants it. Neither school is mandatory.

| Dependency characteristic | Implication                                                                                                                                                                                   |
| ------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Private                   | Not shared across tests; a deterministic in-memory collaborator can usually be real.                                                                                                          |
| Shared                    | Mutable resources shared across tests can cause interference; isolate/reset them or replace with a double.                                                                                    |
| Volatile                  | Requires an external runtime environment or is nondeterministic (database, network, time); control or replace it in unit tests, verify the real boundary in integration tests where relevant. |

Characteristics can overlap. A private dependency may be volatile, and a shared immutable dependency may be safe. Do not mock every collaborator by default. Stub predetermined inputs, use fakes for simple realistic substitutes, and use mocks/spies for meaningful outgoing interactions. Mock owned contracts rather than third-party internals; verify actual third-party compatibility separately. Never mock the subject under test. Prefer state/output assertions; verify interactions only if they express a required observable side effect or contract (e.g. no commit on validation failure), not incidental call counts/order.

### Four pillars of unit testing

| Pillar                         | Practical implication                                                                                         |
| ------------------------------ | ------------------------------------------------------------------------------------------------------------- |
| Protection against regressions | Cover meaningful business, contract and risk behavior, including edge cases.                                  |
| Resistance to refactoring      | Assert public observable results; avoid private methods, internal state or incidental implementation details. |
| Fast feedback                  | Keep units deterministic, isolated and free of real external infrastructure.                                  |
| Maintainability                | Clear AAA, explicit meaningful data, descriptive names, minimal setup and focused assertions.                 |

Balance the pillars: a test that catches more regressions but fails on harmless refactoring may have poor long-term value. Use a wider integration test if a narrower test cannot prove the needed behavior. Independent tests must pass in any order; use controlled clocks/randomness when relevant, no fixed sleeps, no dependency on other tests or shared mutable state. Avoid branching or duplicating the production algorithm in assertions. Parameterize cases with the same behavior and distinct documented inputs/expectations; use one logical behavior and assertion (related checks may prove one outcome).

## Mocking database-dependent logic

Unit tests substitute real database access through Application-owned repository and Unit of Work contracts when needed. Use Data/scalar outputs, not tracked entities. Mock `CommitAsync` where relevant; verify successful writes commit and validation failures do not commit when that is part of the behavior being protected. Do not mock EF internals or pretend mocks prove database behavior.

## Test data

Prefer descriptive test data.

Good:

```csharp
Record publishedRecord = new Record
{
    Id = 42,
    RecordName = "PublishedRecord",
    RecordMetadata = new RecordMetadata { Status = "Published" }
};
```

Avoid meaningless data:

```csharp
Record a = new Record
{
    RecordName = "test"
};
```

Keep case-specific Arrange, Act and Assert steps directly inside each test method. Do not create or call private test helper methods for constructing data, setting up mocks, performing actions or asserting outcomes. Do not move such helpers into another class merely to bypass the rule. Prefer readable explicit repetition over hidden setup. Use `[Theory]` and documented `[InlineData]` when the same behavior is tested with multiple inputs. Do not use `[MemberData]`. Dedicated framework fixtures may manage expensive shared infrastructure (database, API host, browser lifecycle), but must not hide case-specific setup, assertions or introduce test-order dependence.

## Test class naming

For .NET test classes use `SubjectTests`; for Angular use the same name for the `describe` suite. The subject identifies the class, component or functionality under test.

## C# style inside tests

Follow the same readable C# style as production code.

Use full braces.

Use descriptive variable names.

Avoid unclear abbreviations.

Keep all case-specific setup in the test method; no private test helper methods or local functions that hide test behavior.

Good:

```csharp
int existingRecordId = 42;
Record incomingRecord = new Record { Id = existingRecordId, RecordName = "Updated record" };
Record existingRecord = new Record { Id = existingRecordId, RecordName = "Original record" };
```

Bad:

```csharp
int id = 42;
Record a = new Record { Id = id, RecordName = "A" };
Record b = new Record { Id = id, RecordName = "B" };
```

## Critical review rule

When generating tests, check whether the tests are:

- based on a documented reviewed requirement or technical contract, linked risk/case and clear test goal
- verifying the stated hypothesis where relevant
- testing real business behavior
- named clearly with DAMP naming
- structured with Arrange, Act, Assert
- using one logical assertion
- covering success, failure, and edge cases where relevant
- avoiding framework behavior
- avoiding meaningless coverage
- using appropriate real collaborators and test doubles
- selecting test techniques and levels by risk and evidence, justifying significant exclusions, maintaining traceability and reporting actual test results
- keeping test setup explicit without private test helpers; fixtures only for infrastructure lifecycle

If a requested test is low-value, say so and propose a better test target.
