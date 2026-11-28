using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Locations.GetContinents
{
    /// <summary>Handles the get continents use case.</summary>
    public class GetContinentsHandler
    {
        private readonly ILocationsRepository _locations;

        /// <summary>Initializes a new GetContinentsHandler instance.</summary>
        /// <param name="locations">The locations repository.</param>
        public GetContinentsHandler(ILocationsRepository locations)
        {
            _locations = locations;
        }

        /// <summary>Retrieves continents.</summary>
        /// <returns>The continents.</returns>
        public async Task<List<GetContinentsResponse>> GetContinentsAsync()
        {
            List<ContinentDTO> continentsFromDb = await _locations.GetContinentsAsync();

            List<GetContinentsResponse> continentsResponse = continentsFromDb.Select(continent => new GetContinentsResponse
            {
                Id = continent.Id,
                Name = continent.Name
            }).ToList();

            return continentsResponse;
        }
    }
}
