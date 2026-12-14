using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.Auth.IAccountPasswordHasher.cs;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.ExternalLocations.GetExternalCityAndCountry;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.BusinessLogic.Handlers.Accounts.Register;

/// <summary>Handles registration of new user profiles and accounts.</summary>
public class RegisterHandler
{
    private readonly GetExternalCityAndCountryHandler _cities;
    private readonly IUserAccountRepository _userAccounts;
    private readonly IAccountPasswordHasher _passwords;
    private readonly TimeProvider _clock;

    public RegisterHandler(GetExternalCityAndCountryHandler cities, IUserAccountRepository userAccounts, IAccountPasswordHasher passwords, TimeProvider clock)
    {
        _cities = cities;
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

        PasswordValidator.Validate(request.Password);

        string userName = request.UserName?.Trim() ?? string.Empty;

        UserNameValidator.Validate(userName);

        ImportedCityDTO homeCity = await _cities.GetExternalCityAndCountryFromId(request.ExternalCityId);

        var account = new NewAccount(
            request.FirstName.Trim(),
            request.LastName.Trim(),
            birthday,
            now,
            homeCity,
            userName,
            userName.ToUpperInvariant(),
            _passwords.Hash(request.Password));

        User profile = await _userAccounts.CreateAsync(account);

        return profile.Id;
    }
}
