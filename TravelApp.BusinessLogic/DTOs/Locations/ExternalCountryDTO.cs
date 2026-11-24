
namespace TravelApp.BusinessLogic.DTOs.ExternalLocations
{
    /// <summary>Represents a country returned by countries.dev.</summary>
    public class ExternalCountryDTO
    {
        public string Name { get; set; } = string.Empty;
        public string Alpha2Code { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string Subregion { get; set; } = string.Empty;
    }
}
