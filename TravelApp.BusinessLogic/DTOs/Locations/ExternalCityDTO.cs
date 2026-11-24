
namespace TravelApp.BusinessLogic.DTOs.ExternalLocations
{
    /// <summary>Represents a city returned by countries.dev.</summary>
    public class ExternalCityDTO
    {
        public int GeonameId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
    }
}
