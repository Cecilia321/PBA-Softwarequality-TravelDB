using System.ComponentModel.DataAnnotations;
using TravelApp.BusinessLogic.Auth;

namespace TravelApp.BusinessLogic.Handlers.Accounts.Login;

public class LoginRequest
{
    [Required(ErrorMessage = "Brugernavnet skal udfyldes."), StringLength(128, ErrorMessage = "Brugernavnet må højst være 128 tegn.")]
    public string UserName { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = true, ErrorMessage = "Adgangskoden skal udfyldes."), 
        StringLength(PasswordValidator.MaxLength, ErrorMessage = "Adgangskoden må højst være 30 tegn.")]
    public string Password { get; set; } = string.Empty;
}