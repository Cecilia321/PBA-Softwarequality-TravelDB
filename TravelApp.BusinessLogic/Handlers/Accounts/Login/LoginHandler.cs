using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Accounts.Login;

/// <summary>Handles authentication of local user accounts.</summary>
public class LoginHandler
{
    private readonly IUserAccountRepository _userAccounts;
    private readonly IAccountPasswordHasher _passwords;

    /// <summary>Initializes a new CreateCityHandler instance.</summary>
    public LoginHandler(IUserAccountRepository userAccounts, IAccountPasswordHasher passwords)
    {
        _userAccounts = userAccounts;
        _passwords = passwords;
    }

    /// <summary>Verifies the credentials of a user account.</summary>
    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        PasswordValidator.Validate(request.Password);

        string normalizedUserName = request.UserName.Trim().ToUpperInvariant();

        var account = await _userAccounts.FindAsync(normalizedUserName);

        bool passwordMatches = _passwords.Verify(account?.PasswordHash, request.Password);

        if (account is null || !passwordMatches)
        {
            return null;
        }

        return new LoginResponse
        {
            UserId = account.UserId,
            UserName = account.UserName,
            IsAdmin = account.IsAdmin
        };
    }
}
