using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces.ExternalApiInterfaces;

namespace TravelApp.BusinessLogic.Handlers.ExternalLocations.SearchExternalCities
{
    /// <summary>Searches cities from External API</summary>
    public class SearchExternalCitiesHandler
    {
        private readonly IExternalLocationsClient _client;

        public SearchExternalCitiesHandler(IExternalLocationsClient client)
        {
            _client = client;
        }

        /// <summary>Searches cities from External API.</summary>
        /// <param name="request">The city name and optional country code.</param>
        /// <returns>The matching cities.</returns>
        /// <exception cref="TravelAppValidationException">If the country code is not provided or is not two letters.</exception>
        public async Task<List<ExternalCityDTO>> SearchCitiesAsync(SearchExternalCitiesRequest request)
        {
            string? cityName = request.CityName?.Trim();
            bool cityNameIsProvided = cityName is not null;
            bool cityNameIsNotLetters = cityName?.All(char.IsLetter) is false;

            if (cityNameIsProvided && cityNameIsNotLetters)
            {
                throw new TravelAppValidationException("Bynavnet må kun indeholde bogstaver.");
            }

            string? countryCode = request.CountryCode?.Trim();
            bool countryCodeIsProvided = countryCode is not null;
            bool countryCodeIsNotTwoLetters = countryCode?.Length != 2;
            bool countryCodeIsNotLetters = countryCode?.All(char.IsLetter) is false;

            if (countryCodeIsProvided && (countryCodeIsNotTwoLetters || countryCodeIsNotLetters))
            {
                throw new TravelAppValidationException("Landekoden skal være på to bogstaver.");
            }

            if (cityNameIsProvided is false && countryCodeIsProvided is false)
            {
                throw new TravelAppValidationException("Angiv enten et bynavn eller en landekode.");
            }

            List<ExternalCityDTO>? externalCities = await _client.SearchCitiesAsync(cityName ?? string.Empty, countryCode?.ToUpperInvariant());
            return externalCities ?? new List<ExternalCityDTO>();
        }
    }
}