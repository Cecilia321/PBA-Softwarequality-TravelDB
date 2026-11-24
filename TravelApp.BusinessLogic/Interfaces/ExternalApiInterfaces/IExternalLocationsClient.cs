
using TravelApp.BusinessLogic.DTOs.ExternalLocations;

namespace TravelApp.BusinessLogic.Interfaces
{
    /// <summary>Defines operations against the external geography API.</summary>
    public interface IExternalLocationsClient
    {
        Task<List<ExternalCityDTO>> SearchCitiesAsync(string name, string? countryCode);

        Task<ExternalCityDTO?> GetCityByIdAsync(int externalCityId);

        Task<ExternalCountryDTO?> GetCountryByCodeAsync(string countryCode);
    }
}
