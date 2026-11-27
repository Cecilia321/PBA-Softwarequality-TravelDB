
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelApp.API.ExceptionFilters;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Handlers.ExternalLocations.SearchExternalCities;

namespace TravelApp.API.Controllers
{
    /// <summary>Searches external destinations.</summary>
    /// <remarks>Searching from this API: https://countries.dev/</remarks>
    [ApiController]
    [Route("api/external-locations")]
    public class ExternalLocationsController : ControllerBase
    {
        /// <summary>Searches cities from External API</summary>
        /// <param name="request">The city name and optional country code.</param>
        /// <param name="handler">The handler that searches the cities.</param>
        /// <returns>The matching cities.</returns>
        // GET api/external-locations/cities
        [HttpGet("cities")]
        [ProducesResponseType(typeof(List<ExternalCityDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<ExternalCityDTO>>> SearchCities([FromQuery] SearchExternalCitiesRequest request, [FromServices] SearchExternalCitiesHandler handler)
        {
            List<ExternalCityDTO> result = await handler.SearchCitiesAsync(request);

            return Ok(result);
        }
    }
}
