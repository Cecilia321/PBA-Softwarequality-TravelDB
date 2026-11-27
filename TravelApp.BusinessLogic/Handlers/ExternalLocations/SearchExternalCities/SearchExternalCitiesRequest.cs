namespace TravelApp.BusinessLogic.Handlers.ExternalLocations.SearchExternalCities
{
    /// <summary>Request for searching external cities.</summary>
    public class SearchExternalCitiesRequest
    {
        /// <summary>The name of the city to search for.</summary>
        public string? CityName { get; set; }

        /// <summary>The country code of the country to search for.</summary>
        public string? CountryCode { get; set; }
    }
}
