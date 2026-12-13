using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;

namespace TravelApp.API.ExceptionFilters
{
    /// <summary>
    /// Centralized exception filter that converts exceptions thrown during
    /// controller execution into structured HTTP error responses.
    /// </summary>
    public class TravelExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<TravelExceptionFilter> _logger;

        /// <summary>Initializes a new instance of the <see cref="TravelExceptionFilter"/> class.</summary>
        /// <param name="logger">The logger used for database and unexpected failures.</param>
        public TravelExceptionFilter(ILogger<TravelExceptionFilter> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Handles an exception by identifying its type and mapping it to an appropriate HTTP status code and error message.
        /// Creates a structured JSON error response and marks the exception as handled. Logs database failures and unexpected exceptions
        /// </summary>
        /// <param name="context">The exception context provided by ASP.NET Core, containing the thrown exception and allowing the HTTP response to be configured.</param>
        /// <remarks>
        /// Does not return a value directly.
        /// Instead, updates <see cref="ExceptionContext.Result"/> with an HTTP error response and sets <see cref="ExceptionContext.ExceptionHandled"/> to true.
        /// </remarks>
        public void OnException(ExceptionContext context)
        {
            Exception exception = context.Exception;
            int statusCode;
            string errorMessage;
            string logMessage = string.Empty;

            switch (exception)
            {
                case TravelAppValidationException validationException:
                    statusCode = StatusCodes.Status400BadRequest;
                    errorMessage = validationException.Message;
                    break;

                case TravelAppUnauthorizedException unauthorizedException:
                    statusCode = StatusCodes.Status401Unauthorized;
                    errorMessage = unauthorizedException.Message;
                    break;

                case TravelAppForbiddenException forbiddenException:
                    statusCode = StatusCodes.Status403Forbidden;
                    errorMessage = forbiddenException.Message;
                    break;

                case TravelAppNotFoundException notFoundException:
                    statusCode = StatusCodes.Status404NotFound;
                    errorMessage = notFoundException.Message;
                    break;

                case TravelAppConflictException conflictException:
                    statusCode = StatusCodes.Status409Conflict;
                    errorMessage = conflictException.Message;
                    break;


                case UnauthorizedAccessException:
                    statusCode = StatusCodes.Status401Unauthorized;
                    errorMessage = "Du er ikke logget ind.";
                    break;

                case DbUpdateConcurrencyException concurrencyException:
                    statusCode = StatusCodes.Status409Conflict;
                    errorMessage = concurrencyException.Message;
                    logMessage = $"{nameof(OnException)}: {errorMessage}";
                    _logger.LogWarning(logMessage);
                    break;

                case DbUpdateException updateException:
                    statusCode = StatusCodes.Status500InternalServerError;
                    errorMessage = updateException.Message;
                    logMessage = $"{nameof(OnException)}: {errorMessage}";
                    _logger.LogWarning(logMessage);
                    break;

                case JsonException jsonException:
                    statusCode = StatusCodes.Status500InternalServerError;
                    errorMessage = jsonException.Message;
                    logMessage = $"{nameof(OnException)}: {errorMessage}";
                    _logger.LogWarning(logMessage);
                    break;

                default:
                    statusCode = StatusCodes.Status500InternalServerError;
                    if (exception.InnerException is not null)
                    {
                        errorMessage = exception.InnerException.Message;
                    }
                    else
                    {
                        errorMessage = exception.Message;
                    }
                    // Skabelonen er fast, så loggen kan samle ens fejl. (Tilføjet efter SonarCloud analysen)
                    _logger.LogWarning("{Operation}: {ErrorMessage}", nameof(OnException), errorMessage);
                    break;
            }

            // ErrorResponse is our custom class to display error msgs, in json format.
            // Could also send to ObjetResult the errorMessage string, but it's better to have a structured response.
            ErrorResponse errorResponse = new ErrorResponse
            {
                Error = errorMessage
            };

            // ObjectResult is an ASP.NET Core result type that allows you to return an object as the HTTP response body.
            ObjectResult result = new ObjectResult(errorResponse)
            {
                StatusCode = statusCode
            };

            // context.Result allows you to specify what HTTP response ASP.NET Core should return to the client.
            context.Result = result;

            // Tells ASP.NET Core that the exception has been handled, so the exception filter has finished processing it.
            context.ExceptionHandled = true;
        }
    }
}
