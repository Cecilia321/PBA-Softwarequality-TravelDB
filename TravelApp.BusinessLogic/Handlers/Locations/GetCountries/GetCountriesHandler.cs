using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Locations.GetCountries
{
    /// <summary>Handles the get countries use case.</summary>
    public class GetCountriesHandler
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>Initializes a new GetCountriesHandler instance.</summary>
        /// <param name="unitOfWork">The unit of work.</param>
        public GetCountriesHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>Retrieves countries.</summary>
        /// <param name="continentId">The continent identifier to filter by, or null for all continents.</param>
        /// <returns>The matching countries.</returns>
        public async Task<List<GetCountriesResponse>> GetCountriesAsync(int? continentId)
        {
            List<CountryDTO> countriesFromDb = await _unitOfWork.Locations.GetCountriesAsync(continentId);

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
