namespace TravelApp.BusinessLogic.DTOs.Locations;

/// <summary>Contains a city visited on a completed trip.</summary>
public class VisitedCityDTO
{
    /// <summary>Gets or sets the city identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the city name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the country name.</summary>
    public string Country { get; set; } = string.Empty;
}
