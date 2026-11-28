using System;
using System.Collections.Generic;

namespace TravelApp.BusinessLogic.Models;

public partial class UserAccount
{
    public int Id { get; set; }

    public int TravelUserId { get; set; }

    public string UserName { get; set; } = null!;

    public string NormalizedUserName { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public bool IsAdmin { get; set; }

    public virtual User TravelUser { get; set; } = null!;
}
