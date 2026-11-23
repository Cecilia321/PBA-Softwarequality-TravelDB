using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Accounts.Login;

public class LoginHandler(IUserAccountRepository accounts, IAccountPasswordHasher passwords)
{
    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        string normalizedUserName = request.UserName.Trim().ToUpperInvariant();
        var account = await accounts.FindAsync(normalizedUserName);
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