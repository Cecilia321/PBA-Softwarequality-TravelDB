using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Accounts.Register;

public class RegisterHandler(IUserAccountRepository accounts, IAccountPasswordHasher passwords, TimeProvider clock)
{
    public async Task<int> RegisterAsync(RegisterRequest request)
    {
        DateTime now = clock.GetUtcNow().UtcDateTime;

        if (request.Birthday is not DateOnly birthday || birthday > DateOnly.FromDateTime(now))
        {
            throw new TravelAppValidationException("Angiv en fødselsdato, der ikke ligger i fremtiden.");
        }

        if (!PasswordValidator.IsValid(request.Password))
        {
            throw new TravelAppValidationException($"Adgangskoden skal være på {PasswordValidator.MinLength}–{PasswordValidator.MaxLength} tegn.");
        }

        string userName = request.UserName.Trim();

        var account = new NewAccount(
            request.FirstName.Trim(),
            request.LastName.Trim(),
            birthday,
            now,
            request.CityId,
            userName,
            userName.ToUpperInvariant(),
            passwords.Hash(request.Password));

        return await accounts.CreateAsync(account);
    }
}