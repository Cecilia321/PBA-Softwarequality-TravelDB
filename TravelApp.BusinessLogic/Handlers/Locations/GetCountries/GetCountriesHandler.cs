using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Locations.GetCountries
{
    /// <summary>Handles the get countries use case.</summary>
    public class GetCountriesHandler
    {
        private readonly ILocationsRepository _locations;

        /// <summary>Initializes a new GetCountriesHandler instance.</summary>
        /// <param name="locations">The locations repository.</param>
        public GetCountriesHandler(ILocationsRepository locations)
        {
            _locations = locations;
        }

        /// <summary>Retrieves countries.</summary>
        /// <param name="continentId">The continent identifier to filter by, or null for all continents.</param>
        /// <returns>The matching countries.</returns>
        public async Task<List<GetCountriesResponse>> GetCountriesAsync(int? continentId)
        {
            List<CountryDTO> countriesFromDb = await _locations.GetCountriesAsync(continentId);

            List<GetCountriesResponse> countriesResponse = countriesFromDb.Select(country => new GetCountriesResponse
            {
                Id = country.Id,
                ContinentId = country.ContinentId,
                Name = country.Name
            }).ToList();

            return countriesResponse;
        }
    }
}
