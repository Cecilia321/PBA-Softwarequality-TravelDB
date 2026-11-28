using System.ComponentModel.DataAnnotations;
using TravelApp.BusinessLogic.Auth;

namespace TravelApp.BusinessLogic.Handlers.Accounts.Register;

public class RegisterRequest
{
    [Required, StringLength(128)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(128)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    public DateOnly? Birthday { get; set; }

    [Range(1, int.MaxValue)]
    public int ExternalCityId { get; set; }

    [Required]
    public string UserName { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}