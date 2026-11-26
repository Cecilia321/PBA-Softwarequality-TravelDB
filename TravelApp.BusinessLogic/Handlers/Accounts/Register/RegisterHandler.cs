using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.UnitOfWork_Interfaces;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.BusinessLogic.Handlers.Accounts.Register;

/// <summary>Handles registration of new user profiles and accounts.</summary>
public class RegisterHandler
{
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;
    private readonly IAccountPasswordHasher _passwords;
    private readonly TimeProvider _clock;

    public RegisterHandler(IUnitOfWorkFactory unitOfWorkFactory, IAccountPasswordHasher passwords, TimeProvider clock)
    {
        _unitOfWorkFactory = unitOfWorkFactory;
        _passwords = passwords;
        _clock = clock;
    }

    /// <summary>Registers a new user account. </summary>
    public async Task<int> RegisterAsync(RegisterRequest request)
    {
        await using IUnitOfWork unitOfWork = _unitOfWorkFactory.Create();

        DateTime now = _clock.GetUtcNow().UtcDateTime;

        if (request.Birthday is not DateOnly birthday || birthday > DateOnly.FromDateTime(now))
        {
            throw new TravelAppValidationException("Angiv en fødselsdato, der ikke ligger i fremtiden.");
        }

        if (!PasswordValidator.IsValid(request.Password))
        {
            throw new TravelAppValidationException($"Adgangskoden skal være på {PasswordValidator.MinLength}–{PasswordValidator.MaxLength} tegn.");
        }

        bool cityExists = await unitOfWork.Locations.CityExistsAsync(request.CityId);

        if (!cityExists)
        {
            throw new TravelAppValidationException("Byen findes ikke.");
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
            _passwords.Hash(request.Password));

        User profile = unitOfWork.UserAccounts.Create(account);

        await unitOfWork.CommitAsync();

        return profile.Id;
    }
}