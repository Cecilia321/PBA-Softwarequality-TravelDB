using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Locations.GetCity
{
    /// <summary>Handles the get city use case.</summary>
    public class GetCityHandler
    {
        private readonly ILocationsRepository _locations;

        /// <summary>Initializes a new GetCitiesHandler instance.</summary>
        /// <param name="locations">The locations repository.</param>
        public GetCityHandler(ILocationsRepository locations)
        {
            _locations = locations;
        }

        /// <summary>Retrieves a city.</summary>
        /// <param name="cityId">The city identifier.</param>
        /// <returns>The city.</returns>
        /// <exception cref="TravelAppNotFoundException">Thrown when the city does not exist.</exception>
        public async Task<GetCityResponse> GetCityAsync(int cityId)
        {
            CityDTO? cityFromDb = await _locations.GetCityAsync(cityId);
            if (cityFromDb is null)
            {
                throw new TravelAppNotFoundException($"City with ID {cityId} was not found.");
            }

            GetCityResponse response = new GetCityResponse
            {
                Id = cityFromDb.Id,
                CountryId = cityFromDb.CountryId,
                Name = cityFromDb.Name
            };

            return response;
        }
    }
}
