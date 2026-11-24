using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Accounts.Login;

/// <summary>Handles authentication of local user accounts.</summary>
public class LoginHandler(IUnitOfWork unitOfWork, IAccountPasswordHasher passwords)
{
    /// <summary>Verifies the credentials of a user account.</summary>
    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        string normalizedUserName = request.UserName.Trim().ToUpperInvariant();

        var account = await unitOfWork.UserAccounts.FindAsync(normalizedUserName);

        bool passwordMatches = passwords.Verify(account?.PasswordHash, request.Password);

        if (account is null || !passwordMatches)
        {
            return null;
        }

        return new LoginResponse
        {
            UserId = account.UserId,
            UserName = account.UserName
        };
    }
}