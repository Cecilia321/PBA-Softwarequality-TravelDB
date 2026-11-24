using System;
using System.Collections.Generic;

namespace TravelApp.BusinessLogic.Models;

public partial class Continent
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Country> Countries { get; set; } = new List<Country>();
}
