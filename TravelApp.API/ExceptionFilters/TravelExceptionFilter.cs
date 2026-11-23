using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;

namespace TravelApp.API.ExceptionFilters;

public class TravelExceptionFilter(ILogger<TravelExceptionFilter> logger) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        switch (context.Exception)
        {
            case TravelAppValidationException validation:
                SetResponse(context, StatusCodes.Status400BadRequest, validation.Message);
                break;

            case TravelAppConflictException conflict:
                SetResponse(context, StatusCodes.Status409Conflict, conflict.Message);
                break;

            default:
                logger.LogError(context.Exception, "Uventet fejl ved behandling af en API-request.");
                SetResponse(context, StatusCodes.Status500InternalServerError, "Der opstod en uventet serverfejl.");
                break;
        }
    }

    private static void SetResponse(ExceptionContext context, int statusCode, string message)
    {
        context.Result = new ObjectResult(new ErrorResponse { Error = message })
        {
            StatusCode = statusCode
        };

        context.ExceptionHandled = true;
    }
}