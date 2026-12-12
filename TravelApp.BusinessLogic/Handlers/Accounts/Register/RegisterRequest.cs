using System.ComponentModel.DataAnnotations;
using TravelApp.BusinessLogic.Auth;

namespace TravelApp.BusinessLogic.Handlers.Accounts.Register;

public class RegisterRequest
{
    [Required(ErrorMessage = "Fornavnet skal udfyldes."), StringLength(128, ErrorMessage = "Fornavnet må højst være 128 tegn.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Efternavnet skal udfyldes."), StringLength(128, ErrorMessage = "Efternavnet må højst være 128 tegn.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Fødselsdatoen skal udfyldes.")]
    public DateOnly? Birthday { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vælg en hjemby.")]
    public int ExternalCityId { get; set; }

    [Required(ErrorMessage = "Brugernavnet skal udfyldes.")]
    public string UserName { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = true, ErrorMessage = "Adgangskoden skal udfyldes.")]
    public string Password { get; set; } = string.Empty;
}