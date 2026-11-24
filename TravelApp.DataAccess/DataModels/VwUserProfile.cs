using System;
using System.Collections.Generic;

<<<<<<<< HEAD:TravelApp.DataAccess/Models/Views/VwUserProfile.cs
namespace TravelApp.DataAccess.Models.Views;
========
namespace TravelApp.DataAccess.DataModels;
>>>>>>>> master:TravelApp.DataAccess/DataModels/VwUserProfile.cs

public partial class VwUserProfile
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public int? Age { get; set; }

    public string HomeCity { get; set; } = null!;

    public string HomeCountry { get; set; } = null!;

    public DateTime MemberSince { get; set; }

    public int? ReviewedTrips { get; set; }

    public int? ReviewCount { get; set; }
}
