namespace TravelApp.BusinessLogic.Handlers.Locations.GetVisitedCities;

/// <summary>Contains one unique city from a user's completed trips.</summary>
public class GetVisitedCitiesResponse
{
    /// <summary>Gets or sets the city identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the city name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the country name.</summary>
    public string Country { get; set; } = string.Empty;
}
