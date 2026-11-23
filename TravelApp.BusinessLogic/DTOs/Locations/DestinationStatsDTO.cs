
namespace TravelApp.BusinessLogic.DTOs.Locations
{
    /// <summary>
    /// Contains destination statistics for a city.
    /// </summary>
    public class DestinationStatsDTO
    {
        public int CityId { get; set; }

        public string City { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public string Continent { get; set; } = string.Empty;

        public int TripCount { get; set; }

        public int CompletedTripCount { get; set; }

        public decimal? AvgStars { get; set; }
    }
}
