using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Locations.GetCityStats
{
    /// <summary>Handles the get city stats use case.</summary>
    public class GetCityStatsHandler
    {
        private readonly ILocationsRepository _locations;

        /// <summary>Initializes a new GetCityStatsHandler instance.</summary>
        /// <param name="locations">The locations repository.</param>
        public GetCityStatsHandler(ILocationsRepository locations)
        {
            _locations = locations;
        }

        /// <summary>Retrieves city stats.</summary>
        /// <param name="cityId">The city identifier.</param>
        /// <returns>The statistics for the city.</returns>
        /// <exception cref="TravelAppNotFoundException">Thrown when the city does not exist.</exception>
        public async Task<GetCityStatsResponse> GetCityStatsAsync(int cityId)
        {
            DestinationStatsDTO? statistics = await _locations.GetCityStatsAsync(cityId);
            if (statistics is null)
            {
                throw new TravelAppNotFoundException($"City with ID {cityId} was not found.");
            }

            GetCityStatsResponse response = new GetCityStatsResponse
            {
                CityId = statistics.CityId,
                City = statistics.City,
                Country = statistics.Country,
                Continent = statistics.Continent,
                TripCount = statistics.TripCount,
                CompletedTripCount = statistics.CompletedTripCount,
                AvgStars = statistics.AvgStars
            };

            return response;
        }
    }
}
