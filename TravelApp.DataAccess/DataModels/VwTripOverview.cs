using System;
using System.Collections.Generic;

<<<<<<<< HEAD:TravelApp.DataAccess/Models/Views/VwTripOverview.cs
namespace TravelApp.DataAccess.Models.Views;
========
namespace TravelApp.DataAccess.DataModels;
>>>>>>>> master:TravelApp.DataAccess/DataModels/VwTripOverview.cs

public partial class VwTripOverview
{
    public int TripId { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public int? DurationDays { get; set; }

    public string TripStatus { get; set; } = null!;

    public string? Cities { get; set; }

    public int CityCount { get; set; }

    public int ReviewCount { get; set; }

    public decimal? AvgStars { get; set; }
}
