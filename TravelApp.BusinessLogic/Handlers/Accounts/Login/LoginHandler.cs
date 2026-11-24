using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.UnitOfWork_Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Accounts.Login;

/// <summary>Handles authentication of local user accounts.</summary>
public class LoginHandler
{
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;
    private readonly IAccountPasswordHasher _passwords;

    /// <summary>Initializes a new CreateCityHandler instance.</summary>
    /// <param name="unitOfWorkFactory">The unit of work factory.</param>
    public LoginHandler(IUnitOfWorkFactory unitOfWorkFactory, IAccountPasswordHasher passwords)
    {
        _unitOfWorkFactory = unitOfWorkFactory;
        _passwords = passwords;
    }

    /// <summary>Verifies the credentials of a user account.</summary>
    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        await using IUnitOfWork unitOfWork = _unitOfWorkFactory.Create();

        string normalizedUserName = request.UserName.Trim().ToUpperInvariant();

        var account = await unitOfWork.UserAccounts.FindAsync(normalizedUserName);

        bool passwordMatches = _passwords.Verify(account?.PasswordHash, request.Password);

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