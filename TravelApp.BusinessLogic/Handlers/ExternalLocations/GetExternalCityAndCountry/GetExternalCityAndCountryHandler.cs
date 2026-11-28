
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.ExternalLocations
{
    /// <summary>Resolves and validates a selected external city.</summary>
    public class GetExternalCityAndCountryHandler
    {
        private readonly IExternalLocationsClient _client;

        public GetExternalCityAndCountryHandler(IExternalLocationsClient client)
        {
            _client = client;
        }

        public async Task<ImportedCityDTO> GetExternalCityAndCountryFromId(int externalCityId)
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

            string continentName;

            // Resolve Americas
            switch (country.Region)
            {
                case "Americas" when country.Subregion == "South America":
                    continentName = "South America";
                    break;

                case "Americas":
                    continentName = "North America";
                    break;

                default:
                    continentName = country.Region;
                    break;
            }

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
