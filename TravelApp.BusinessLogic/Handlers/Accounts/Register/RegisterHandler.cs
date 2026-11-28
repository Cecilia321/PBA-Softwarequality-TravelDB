using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.BusinessLogic.Handlers.Accounts.Register;

/// <summary>Handles registration of new user profiles and accounts.</summary>
public class RegisterHandler
{
    private readonly ILocationsRepository _locations;
    private readonly IUserAccountRepository _userAccounts;
    private readonly IAccountPasswordHasher _passwords;
    private readonly TimeProvider _clock;

    public RegisterHandler(ILocationsRepository locations, IUserAccountRepository userAccounts, IAccountPasswordHasher passwords, TimeProvider clock)
    {
        _locations = locations;
        _userAccounts = userAccounts;
        _passwords = passwords;
        _clock = clock;
    }

    /// <summary>Registers a new user account. </summary>
    public async Task<int> RegisterAsync(RegisterRequest request)
    {
        DateTime now = _clock.GetUtcNow().UtcDateTime;

        if (request.Birthday is not DateOnly birthday || birthday > DateOnly.FromDateTime(now))
        {
            throw new TravelAppValidationException("Angiv en fødselsdato, der ikke ligger i fremtiden.");
        }

        if (!PasswordValidator.IsValid(request.Password))
        {
            throw new TravelAppValidationException($"Adgangskoden skal være på {PasswordValidator.MinLength}–{PasswordValidator.MaxLength} tegn.");
        }

        string userName = request.UserName?.Trim() ?? string.Empty;

        UserNameValidator.Validate(userName);

        bool cityExists = await _locations.CityExistsAsync(request.CityId);

        if (!cityExists)
        {
            throw new TravelAppValidationException("Byen findes ikke.");
        }

        var account = new NewAccount(
            request.FirstName.Trim(),
            request.LastName.Trim(),
            birthday,
            now,
            request.CityId,
            userName,
            userName.ToUpperInvariant(),
            _passwords.Hash(request.Password));

        User profile = await _userAccounts.CreateAsync(account);

        return profile.Id;
    }
}
