
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Exceptions.BaseCustomException;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.DataAccess.ExternalServices
{
    /// <summary>HTTP client for the external API "CountriesDev".</summary>
    public class CountriesDevClient : IExternalLocationsClient
    {
        private readonly HttpClient _httpClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="CountriesDevClient"/> class.
        /// </summary>
        /// <param name="httpClient">The HTTP client to use to make the requests.</param>
        /// <exception cref="ArgumentNullException">If the HTTP client is null.</exception>
        public CountriesDevClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <inheritdoc/>
        public async Task<List<ExternalCityDTO>?> SearchCitiesAsync(string name, string? countryCode)
        {
            string urlEndpoint = $"cities?q={Uri.EscapeDataString(name)}&limit=20";
            if (string.IsNullOrWhiteSpace(countryCode) is false)
            {
                urlEndpoint += $"&country={Uri.EscapeDataString(countryCode)}";
            }

            try
            {
                using HttpResponseMessage response = await _httpClient.GetAsync(urlEndpoint);

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return null;
                }

                response.EnsureSuccessStatusCode();

                List<CountryDevCityDTO>? cities = await response.Content.ReadFromJsonAsync<List<CountryDevCityDTO>>();

                List<ExternalCityDTO>? externalCities = cities?.Select(city => new ExternalCityDTO
                {
                    ExternalCityId = city.GeonameId,
                    Name = city.Name,
                    CountryCode = city.CountryCode,
                }).ToList();

                return externalCities;
            }
            catch (JsonException ex)
            {
                throw new JsonException($"Error parsing JSON from external API: {_httpClient.BaseAddress}", ex);
            }
        }

        /// <inheritdoc/>
        public async Task<ExternalCityDTO?> GetCityByIdAsync(int externalCityId)
        {
            try
            {
                using HttpResponseMessage response = await _httpClient.GetAsync($"cities/{externalCityId}");

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return null;
                }

                response.EnsureSuccessStatusCode();

                CountryDevCityDTO? city = await response.Content.ReadFromJsonAsync<CountryDevCityDTO>();

                ExternalCityDTO? externalCity = city is not null ? new ExternalCityDTO { ExternalCityId = city.GeonameId, Name = city.Name, CountryCode = city.CountryCode } : null;
                return externalCity;
            }
            catch (JsonException ex)
            {
                throw new JsonException($"Error parsing JSON from external API: {_httpClient.BaseAddress}", ex); 
            }
        }

        /// <inheritdoc/>
        public async Task<ExternalCountryDTO?> GetCountryByCodeAsync(string countryCode)
        {
            try
            {
                using HttpResponseMessage response = await _httpClient.GetAsync($"alpha/{Uri.EscapeDataString(countryCode)}");

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return null;
                }

                response.EnsureSuccessStatusCode();

                ExternalCountryDTO? country = await response.Content.ReadFromJsonAsync<ExternalCountryDTO>();
                return country;
            }
            catch (JsonException ex)
            {
                throw new JsonException($"Error parsing JSON from external API: {_httpClient.BaseAddress}", ex);
            }
        }
    }
}
