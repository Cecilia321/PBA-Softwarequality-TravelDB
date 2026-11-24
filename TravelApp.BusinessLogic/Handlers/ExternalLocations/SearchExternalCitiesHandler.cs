
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.ExternalLocations
{
    /// <summary>Searches cities from countries.dev.</summary>
    public class SearchExternalCitiesHandler
    {
        private readonly IExternalLocationsClient _client;

        public SearchExternalCitiesHandler(IExternalLocationsClient client)
        {
            _client = client;
        }

        public async Task<List<ExternalCityDTO>> SearchCitiesAsync(string name, string? countryCode)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new TravelAppValidationException("City name cannot be empty.");
            }

            if (countryCode is not null && (countryCode.Trim().Length != 2 || !countryCode.Trim().All(char.IsLetter)))
            {
                throw new TravelAppValidationException("Country code must contain two letters.");
            }

            return await _client.SearchCitiesAsync(name.Trim(), countryCode?.Trim().ToUpperInvariant());
        }
    }
}
