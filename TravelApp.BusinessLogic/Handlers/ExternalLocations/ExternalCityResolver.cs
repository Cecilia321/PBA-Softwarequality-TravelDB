
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.ExternalLocations
{
    /// <summary>Resolves and validates a selected external city.</summary>
    public class ExternalCityResolver
    {
        private readonly IExternalLocationsClient _client;

        public ExternalCityResolver(IExternalLocationsClient client)
        {
            _client = client;
        }

        public async Task<ImportedCityDTO> ResolveAsync(int externalCityId)
        {
            if (externalCityId <= 0)
            {
                throw new TravelAppValidationException("External city ID must be positive.");
            }

            ExternalCityDTO? city = await _client.GetCityByIdAsync(externalCityId);

            if (city is null)
            {
                throw new TravelAppNotFoundException($"External city {externalCityId} was not found.");
            }

            ExternalCountryDTO? country = await _client.GetCountryByCodeAsync(city.CountryCode);

            if (country is null)
            {
                throw new TravelAppNotFoundException($"Country {city.CountryCode} was not found.");
            }

            string continentName = country.Region switch
            {
                "Americas" when country.Subregion == "South America"
                    => "South America",

                "Americas" => "North America",

                "Europe" => "Europe",
                "Asia" => "Asia",
                "Africa" => "Africa",
                "Oceania" => "Oceania",

                _ => throw new TravelAppValidationException($"Unsupported geographic region: {country.Region}.")
            };

            return new ImportedCityDTO
            {
                ExternalCityId = city.ExternalCityId,
                CityName = city.Name,
                CountryCode = country.Alpha2Code,
                CountryName = country.Name,
                ContinentName = continentName
            };
        }
    }
}
