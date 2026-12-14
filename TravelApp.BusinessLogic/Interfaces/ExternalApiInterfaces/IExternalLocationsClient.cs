using TravelApp.BusinessLogic.DTOs.Locations;

namespace TravelApp.BusinessLogic.Interfaces.ExternalApiInterfaces
{
    /// <summary>Defines operations against the external geography API.</summary>
    public interface IExternalLocationsClient
    {
        /// <summary>Searches cities from the external API.</summary>
        /// <param name="name">The name of the city to search for.</param>
        /// <param name="countryCode">The optional country code to filter by.</param>
        /// <returns>The list of cities found, or null if no cities were found.</returns>
        /// <exception cref="JsonException">If the JSON is invalid.</exception>
        /// <exception cref="Exception">If the request fails.</exception>
        Task<List<ExternalCityDTO>?> SearchCitiesAsync(string name, string? countryCode);

        /// <summary>Gets one city by its ID from the external API.</summary>
        /// <param name="externalCityId">The ID of the city to get.</param>
        /// <returns>The city found, or null if no city was found.</returns>
        /// <exception cref="JsonException">If the JSON is invalid.</exception>
        /// <exception cref="Exception">If the request fails.</exception>
        Task<ExternalCityDTO?> GetCityByIdAsync(int externalCityId);

        /// <summary>Gets one country by its country code from the external API.</summary>
        /// <param name="countryCode">The country code of the country to get.</param>
        /// <returns>The country found, or null if no country was found.</returns>
        /// <exception cref="JsonException">If the JSON is invalid.</exception>
        /// <exception cref="Exception">If the request fails.</exception>
        Task<ExternalCountryDTO?> GetCountryByCodeAsync(string countryCode);
    }
}
