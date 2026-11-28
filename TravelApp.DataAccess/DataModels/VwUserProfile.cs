using System;
using System.Collections.Generic;

namespace TravelApp.DataAccess.DataModels;

public partial class VwUserProfile
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public int? Age { get; set; }

    public string HomeCity { get; set; } = null!;

    public string HomeCountry { get; set; } = null!;

    public DateTime MemberSince { get; set; }

    public int CompletedTrips { get; set; }

    public int PlannedTrips { get; set; }

    public int VisitedCountryCount { get; set; }
}
