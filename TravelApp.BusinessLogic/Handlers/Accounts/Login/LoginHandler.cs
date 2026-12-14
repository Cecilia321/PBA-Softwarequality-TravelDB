using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.Auth.IAccountPasswordHasher.cs;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Accounts.Login;

/// <summary>Handles authentication of local user accounts.</summary>
public class LoginHandler
{
    private readonly IUserAccountRepository _userAccounts;
    private readonly IAccountPasswordHasher _passwords;

    /// <summary>Initializes a new instance of the <see cref="LoginHandler"/> class.</summary>
    /// <param name="userAccounts">Repository for account lookups.</param>
    /// <param name="passwords">Password verification service.</param>
    public LoginHandler(IUserAccountRepository userAccounts, IAccountPasswordHasher passwords)
    {
        _userAccounts = userAccounts;
        _passwords = passwords;
    }

    /// <summary>Verifies the credentials of a user account.</summary>
    /// <param name="request">The login credentials.</param>
    /// <returns>The authenticated user profile.</returns>
    /// <exception cref="TravelAppValidationException">Thrown when the user name or password format is invalid.</exception>
    /// <exception cref="TravelAppUnauthorizedException">Thrown when the credentials do not match a known account.</exception>
    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        PasswordValidator.Validate(request.Password);

        string userName = request.UserName?.Trim() ?? string.Empty;

        UserNameValidator.Validate(userName);

        string normalizedUserName = userName.ToUpperInvariant();

        LoginAccount? account = await _userAccounts.FindAsync(normalizedUserName);

        bool passwordMatches = _passwords.Verify(account?.PasswordHash, request.Password);

        bool credentialsAreInvalid = account is null || passwordMatches is false;

        if (credentialsAreInvalid)
        {
            throw new TravelAppUnauthorizedException("Ugyldigt brugernavn eller adgangskode.");
        }

        LoginResponse response = new LoginResponse
        {
            UserId = account!.UserId,
            UserName = account.UserName,
            IsAdmin = account.IsAdmin
        };

        return response;
    }
}