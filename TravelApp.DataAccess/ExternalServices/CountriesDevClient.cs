
using System.Net;
using System.Net.Http.Json;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.DataAccess.ExternalServices
{
    /// <summary>HTTP client for countries.dev.</summary>
    public class CountriesDevClient : IExternalLocationsClient
    {
        private readonly HttpClient _httpClient;

        public CountriesDevClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>Searches cities by name and optional country code.</summary>
        public async Task<List<ExternalCityDTO>> SearchCitiesAsync(string name, string? countryCode)
        {
            string url = $"cities?q={Uri.EscapeDataString(name)}&limit=20";

            if (!string.IsNullOrWhiteSpace(countryCode))
            {
                url += $"&country={Uri.EscapeDataString(countryCode)}";
            }

            return await _httpClient.GetFromJsonAsync<List<ExternalCityDTO>>(url) ?? new List<ExternalCityDTO>();
        }

        /// <summary>Gets one city by its GeoNames identifier.</summary>
        public async Task<ExternalCityDTO?> GetCityByIdAsync(int externalCityId)
        {
            using HttpResponseMessage response = await _httpClient.GetAsync($"cities/{externalCityId}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<ExternalCityDTO>();
        }

        /// <summary>Gets one country by its ISO code.</summary>
        public async Task<ExternalCountryDTO?> GetCountryByCodeAsync(string countryCode)
        {
            using HttpResponseMessage response = await _httpClient.GetAsync($"alpha/{Uri.EscapeDataString(countryCode)}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<ExternalCountryDTO>();
        }
    }
}
