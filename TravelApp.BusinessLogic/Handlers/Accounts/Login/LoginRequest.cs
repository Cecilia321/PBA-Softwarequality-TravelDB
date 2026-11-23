using System.ComponentModel.DataAnnotations;
using TravelApp.BusinessLogic.Auth;

namespace TravelApp.BusinessLogic.Handlers.Accounts.Login;

public class LoginRequest
{
    [Required, StringLength(128)]
    public string UserName { get; set; } = string.Empty;

    [Required, StringLength(PasswordValidator.MaxLength)]
    public string Password { get; set; } = string.Empty;
}