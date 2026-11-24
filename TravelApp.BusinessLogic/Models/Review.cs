using System;
using System.Collections.Generic;

namespace TravelApp.BusinessLogic.Models;

public partial class Review
{
    public int Id { get; set; }

    public int TripId { get; set; }

    public int UserId { get; set; }

    public string Content { get; set; } = null!;

    public byte Stars { get; set; }

    public virtual Trip Trip { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
