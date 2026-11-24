using Microsoft.AspNetCore.Identity;
using TravelApp.BusinessLogic.Auth;

namespace TravelApp.API.Auth;

public class AspNetPasswordHasher : IAccountPasswordHasher
{
    private readonly PasswordHasher<string> hasher = new();
    private readonly string unknownAccountHash;

    public AspNetPasswordHasher()
    {
        unknownAccountHash = Hash(Guid.NewGuid().ToString("N"));
    }

    public string Hash(string password)
    {
        return hasher.HashPassword(string.Empty, password);
    }

    public bool Verify(string? passwordHash, string password)
    {
        var result = hasher.VerifyHashedPassword(string.Empty, passwordHash ?? unknownAccountHash, password);

        return passwordHash is not null && result != PasswordVerificationResult.Failed;
    }
}