using System;
using System.Collections.Generic;

<<<<<<<< HEAD:TravelApp.DataAccess/Models/Views/VwDestinationStat.cs
namespace TravelApp.DataAccess.Models.Views;
========
namespace TravelApp.DataAccess.DataModels;
>>>>>>>> master:TravelApp.DataAccess/DataModels/VwDestinationStat.cs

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
