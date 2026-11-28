namespace TravelApp.BusinessLogic.Handlers.Users.GetTravelHistory;

/// <summary>One destination visit in a user's travel history.</summary>
public class GetTravelHistoryResponse
{
    /// <summary>Gets or sets the city name.</summary>
    public string City { get; set; } = string.Empty;

    /// <summary>Gets or sets the country name.</summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>Gets or sets the trip identifier.</summary>
    public int TripId { get; set; }

    /// <summary>Gets or sets the trip start date.</summary>
    public DateTime? StartDate { get; set; }

    /// <summary>Gets or sets the trip end date.</summary>
    public DateTime? EndDate { get; set; }

    /// <summary>Gets or sets the trip duration in days.</summary>
    public int DurationDays { get; set; }
}
