
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;

namespace TravelApp.API.Controllers
{
    /// <summary>Searches external destinations.</summary>
    [ApiController]
    [Authorize]
    [Route("api/external-locations")]
    public class ExternalLocationsController : ControllerBase
    {
        /// <summary>Searches cities using countries.dev.</summary>
        [HttpGet("cities")]
        [ProducesResponseType(typeof(List<ExternalCityDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<ExternalCityDTO>>> GetCities([FromServices] SearchExternalCitiesHandler handler,
            [FromQuery] string name, [FromQuery] string? countryCode = null)
        {
            List<ExternalCityDTO> result = await handler.SearchCitiesAsync(name, countryCode);

            return Ok(result);
        }
    }
}
