using System;
using System.Collections.Generic;

namespace TravelApp.BusinessLogic.Models;

public partial class Trip
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public bool IsCompleted { get; set; }

    public string? ExperienceNotes { get; set; }

    public string? PlanNotes { get; set; }

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual User User { get; set; } = null!;

    public virtual ICollection<City> Cities { get; set; } = new List<City>();
}
