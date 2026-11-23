using System;
using System.Collections.Generic;

namespace TravelApp.DataAccess.Models.Views;

public partial class VwDestinationStat
{
    public int CityId { get; set; }

    public string City { get; set; } = null!;

    public string Country { get; set; } = null!;

    public string Continent { get; set; } = null!;

    public int TripCount { get; set; }

    public int CompletedTripCount { get; set; }

    public decimal? AvgStars { get; set; }
}
