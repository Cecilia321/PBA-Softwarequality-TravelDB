using System;
using System.Collections.Generic;

namespace TravelApp.BusinessLogic.Models;

public partial class Country
{
    public int Id { get; set; }

    public int ContinentId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<City> Cities { get; set; } = new List<City>();

    public virtual Continent Continent { get; set; } = null!;
    public string? Alpha2Code { get; set; }
}
