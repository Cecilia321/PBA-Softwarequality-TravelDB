namespace TravelApp.BusinessLogic.DTOs.ExternalLocations
{
    /// <summary>Represents a city from the external catalogue.</summary>
    public class ExternalCityDTO
    {
        public int ExternalCityId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
    }
}
