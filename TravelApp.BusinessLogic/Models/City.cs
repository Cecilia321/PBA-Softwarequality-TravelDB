using System;
using System.Collections.Generic;

namespace TravelApp.BusinessLogic.Models;

public partial class City
{
    public int Id { get; set; }

    public int CountryId { get; set; }

    public string Name { get; set; } = null!;

    public virtual Country Country { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();

    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();

    public int? ExternalCityId { get; set; }
}
