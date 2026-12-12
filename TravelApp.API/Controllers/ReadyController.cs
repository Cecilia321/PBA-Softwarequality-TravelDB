using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelApp.API.ExceptionFilters;
using TravelApp.BusinessLogic.Handlers.Ready;

namespace TravelApp.API.Controllers;

/// <summary>Exposes the readiness check used before API tests.</summary>
[ApiController]
[Route("api/ready")]
public class ReadyController : ControllerBase
{
    /// <summary>Checks that the API can query SQL Server.</summary>
    /// <remarks>
    /// The check has three rules:
    ///     1. No login is required.
    ///     2. The call takes no parameters.
    ///     3. The only database work is SELECT 1.
    /// HTTP 200 means that query returned 1. A database failure returns 500.
    /// </remarks>
    /// <param name="getReadyHandler">The handler that runs the database check.</param>
    /// <returns>True when the database returned 1.</returns>
    // GET api/ready
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<bool>> GetReady([FromServices] GetReadyHandler getReadyHandler)
    {
        bool databaseResponded = await getReadyHandler.ExecuteAsync();

        return Ok(databaseResponded);
    }
}
