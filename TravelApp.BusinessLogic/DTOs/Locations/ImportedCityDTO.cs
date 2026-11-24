
namespace TravelApp.BusinessLogic.DTOs.ExternalLocations
{
    /// <summary>Verified geographic information ready for local persistence.</summary>
    public class ImportedCityDTO
    {
        public int ExternalCityId { get; set; }
        public string CityName { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
        public string ContinentName { get; set; } = string.Empty;
    }
}
