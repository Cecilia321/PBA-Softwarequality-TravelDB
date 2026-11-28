using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Locations.GetCities
{
    /// <summary>Handles the get cities use case.</summary>
    public class GetCitiesHandler
    {
        private readonly ILocationsRepository _locations;

        /// <summary>Initializes a new GetCitiesHandler instance.</summary>
        /// <param name="locations">The locations repository.</param>
        public GetCitiesHandler(ILocationsRepository locations)
        {
            _locations = locations;
        }

        /// <summary>Retrieves cities.</summary>
        /// <param name="request">The filter and sort options.</param>
        /// <returns>The matching cities.</returns>
        /// <exception cref="TravelAppValidationException">Thrown when the search text is empty.</exception>
        public async Task<List<GetCitiesResponse>> GetCitiesAsync(GetCitiesRequest request)
        {
            if (request.Search is not null && string.IsNullOrWhiteSpace(request.Search))
            {
                throw new TravelAppValidationException("Bysøgningen må ikke være tom.");
            }

            GetCitiesFilterDTO filter = new GetCitiesFilterDTO
            {
                CountryId = request.CountryId,
                Search = request.Search?.Trim(),
                Descending = request.Descending
            };

            List<CityDTO> citiesFromDb = await _locations.GetCitiesAsync(filter);

            List<GetCitiesResponse> cities = citiesFromDb.Select(city => new GetCitiesResponse
            {
                Id = city.Id,
                CountryId = city.CountryId,
                Name = city.Name
            }).ToList();

            return cities;
        }
    }
}
