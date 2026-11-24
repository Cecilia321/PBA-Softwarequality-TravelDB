using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;

namespace TravelApp.API.ExceptionFilters;

/// <summary>
/// Centralized exception filter that converts exceptions thrown during
/// controller execution into structured HTTP error responses.
/// </summary>
public class TravelExceptionFilter(ILogger<TravelExceptionFilter> logger) : IExceptionFilter
{
    /// <summary>Maps exceptions to their corresponding HTTP status codes.</summary>
    public void OnException(ExceptionContext context)
    {
        switch (context.Exception)
        {
            case TravelAppValidationException validation:
                SetResponse(context, StatusCodes.Status400BadRequest, validation.Message);
                break;

            case TravelAppNotFoundException notFound:
                SetResponse(context, StatusCodes.Status404NotFound, notFound.Message);
                break;

            case TravelAppConflictException conflict:
                SetResponse(context, StatusCodes.Status409Conflict, conflict.Message);
                break;

            case TravelAppForbiddenException forbidden:
                SetResponse(context, StatusCodes.Status403Forbidden, forbidden.Message);
                break;

            case UnauthorizedAccessException:
                SetResponse(context, StatusCodes.Status401Unauthorized, "Authentication is required.");
                break;

            case DbUpdateConcurrencyException:
                SetResponse(context, StatusCodes.Status409Conflict, "The data was modified or deleted by another operation.");
                break;

            default:
                logger.LogError(context.Exception, "Unexpected error while processing a TravelApp request.");

                SetResponse(context,
                    StatusCodes.Status500InternalServerError, "An unexpected server error occurred.");
                break;
        }
    }

    /// <summary>Creates a structured HTTP error response.</summary>
    private static void SetResponse(ExceptionContext context, int statusCode, string message)
    {
        context.Result = new ObjectResult(new ErrorResponse
        {
            Error = message
        })
        {
            StatusCode = statusCode
        };

        context.ExceptionHandled = true;
    }
}