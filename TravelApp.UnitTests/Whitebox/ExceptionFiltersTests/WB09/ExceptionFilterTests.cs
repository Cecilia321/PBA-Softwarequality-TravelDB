using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using System.Text.Json;
using TravelApp.API.ExceptionFilters;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;

namespace TravelApp.UnitTests.Whitebox.ExceptionFiltersTests.WB09;

/// <summary>
/// WB09-S1: Mapping specific exception types not covered by Postman.
/// WB09-S2: Handling unknown exceptions with and without an inner exception.
/// WB09-S3: Mapping exceptions to the correct HTTP status codes.
/// </summary>
public class ExceptionFilterTests
{
    private readonly TravelExceptionFilter _exceptionFilter;

    public ExceptionFilterTests()
    {
        NullLogger<TravelExceptionFilter> logger = NullLogger<TravelExceptionFilter>.Instance;

        _exceptionFilter = new TravelExceptionFilter(logger);
    }

    public static TheoryData<Exception, int, string> SpecificExceptionCases
    {
        get
        {
            TheoryData<Exception, int, string> testCases = new();

            string unauthorizedMessage = "Ugyldigt brugernavn eller adgangskode.";
            string unauthorizedAccessMessage = "Du er ikke logget ind.";
            string concurrencyMessage = "Samtidig ændring af data.";
            string databaseUpdateMessage = "Databaseopdatering mislykkedes.";
            string jsonErrorMessage = "JSON kunne ikke behandles.";

            TravelAppUnauthorizedException unauthorizedException = new TravelAppUnauthorizedException(unauthorizedMessage);
            UnauthorizedAccessException unauthorizedAccessException = new UnauthorizedAccessException();
            DbUpdateConcurrencyException concurrencyException = new DbUpdateConcurrencyException(concurrencyMessage);
            DbUpdateException databaseUpdateException = new DbUpdateException(databaseUpdateMessage);
            JsonException jsonException = new JsonException(jsonErrorMessage);

            // WB09-S1, WB09-S3: Invalid authentication credentials.
            testCases.Add(unauthorizedException, StatusCodes.Status401Unauthorized, unauthorizedMessage);

            // WB09-S1, WB09-S3: Missing or invalid authenticated user identity.
            testCases.Add(unauthorizedAccessException, StatusCodes.Status401Unauthorized, unauthorizedAccessMessage);

            // WB09-S1, WB09-S3: Database concurrency conflict.
            testCases.Add(concurrencyException, StatusCodes.Status409Conflict, concurrencyMessage);

            // WB09-S1, WB09-S3: Database update failure.
            testCases.Add(databaseUpdateException, StatusCodes.Status500InternalServerError, databaseUpdateMessage);

            // WB09-S1, WB09-S3: JSON processing failure.
            testCases.Add(jsonException, StatusCodes.Status500InternalServerError, jsonErrorMessage);

            return testCases;
        }
    }

    public static TheoryData<Exception, string> UnknownExceptionCases
    {
        get
        {
            TheoryData<Exception, string> testCases = new();

            string exceptionMessage = "En uventet fejl opstod.";
            string innerExceptionMessage = "Den underliggende fejl opstod.";

            InvalidOperationException exceptionWithoutInnerException = new InvalidOperationException(exceptionMessage);

            Exception innerException = new Exception(innerExceptionMessage);

            InvalidOperationException exceptionWithInnerException = new InvalidOperationException(exceptionMessage, innerException);

            // WB09-S2, WB09-S3: Unknown exception without an inner exception.
            testCases.Add(exceptionWithoutInnerException, exceptionMessage);

            // WB09-S2, WB09-S3: Unknown exception with an inner exception.
            testCases.Add(exceptionWithInnerException, innerExceptionMessage);

            return testCases;
        }
    }

    // Test case: ......... WB09-S1, WB09-S3
    // Test level: ........ Unit Test
    // Layer: ............. Presentation
    // Testing Approach: .. Classical
    // Verification: ...... State-based
    // Test Doubles: ...... Null Object (Logger)
    // Test Design: ....... Branch Testing, Parameterized Testing
    // Why: ............... De exception-typer, som ikke allerede testes i Postman, skal omsættes til den korrekte HTTP-statuskode og fejlbesked.
    [Theory]
    [MemberData(nameof(SpecificExceptionCases), DisableDiscoveryEnumeration = true)]
    public void OnException_WhenExceptionTypeIsKnown_ShouldSetExpectedErrorResponse(Exception exception, int expectedStatusCode, string expectedErrorMessage)
    {
        // Arrange
        DefaultHttpContext httpContext = new DefaultHttpContext();
        RouteData routeData = new RouteData();
        ActionDescriptor actionDescriptor = new ActionDescriptor();

        ActionContext actionContext = new ActionContext(httpContext, routeData, actionDescriptor);

        List<IFilterMetadata> filters = new List<IFilterMetadata>();

        ExceptionContext exceptionContext = new ExceptionContext(actionContext, filters)
        {
            Exception = exception
        };

        ErrorResponse expectedErrorResponse = new ErrorResponse
        {
            Error = expectedErrorMessage
        };

        ObjectResult expectedResult = new ObjectResult(expectedErrorResponse)
        {
            StatusCode = expectedStatusCode
        };

        // Act
        _exceptionFilter.OnException(exceptionContext);

        // Assert
        exceptionContext.Result.Should().BeEquivalentTo(expectedResult);
    }

    // Test case: ......... WB09-S2, WB09-S3
    // Test level: ........ Unit Test
    // Layer: ............. Presentation
    // Testing Approach: .. Classical
    // Verification: ...... State-based
    // Test Doubles: ...... Null Object (Logger)
    // Test Design: ....... Branch Testing, Parameterized Testing
    // Why: ............... Ukendte exceptions skal håndteres med HTTP 500, og den nuværende implementation vælger fejlbeskeden afhængigt af, om der findes en InnerException.
    [Theory]
    [MemberData(nameof(UnknownExceptionCases), DisableDiscoveryEnumeration = true)]
    public void OnException_WhenExceptionTypeIsUnknown_ShouldSetInternalServerErrorResponse(Exception exception, string expectedErrorMessage)
    {
        // Arrange
        DefaultHttpContext httpContext = new DefaultHttpContext();
        RouteData routeData = new RouteData();
        ActionDescriptor actionDescriptor = new ActionDescriptor();

        ActionContext actionContext = new ActionContext(httpContext, routeData, actionDescriptor);

        List<IFilterMetadata> filters = new List<IFilterMetadata>();

        ExceptionContext exceptionContext = new ExceptionContext(actionContext, filters)
        {
            Exception = exception
        };

        ErrorResponse expectedErrorResponse = new ErrorResponse
        {
            Error = expectedErrorMessage
        };

        ObjectResult expectedResult = new ObjectResult(expectedErrorResponse)
        {
            StatusCode = StatusCodes.Status500InternalServerError
        };

        // Act
        _exceptionFilter.OnException(exceptionContext);

        // Assert
        exceptionContext.Result.Should().BeEquivalentTo(expectedResult);
    }
}