using Microsoft.AspNetCore.Identity;
using TravelApp.BusinessLogic.Auth.IAccountPasswordHasher.cs;

namespace TravelApp.API.Auth;

/// <summary> Hashes and verifies account passwords using ASP.NET Core password hashing. </summary>
public class AspNetPasswordHasher : IAccountPasswordHasher
{
    private readonly PasswordHasher<string> hasher = new();
    private readonly string unknownAccountHash;

    /// <summary>  Initializes a new instance of the PasswordHasher class. </summary>
    public AspNetPasswordHasher()
    {
        unknownAccountHash = Hash(Guid.NewGuid().ToString("N"));
    }

    /// <summary> Hashes a password using ASP.NET Core's password hashing algorithm. </summary>
    public string Hash(string password)
    {
        return hasher.HashPassword(string.Empty, password);
    }

    /// <summary> Determines whether a password matches the specified hash. </summary>
    public bool Verify(string? passwordHash, string password)
    {
        var result = hasher.VerifyHashedPassword(string.Empty, passwordHash ?? unknownAccountHash, password);

        return passwordHash is not null && result != PasswordVerificationResult.Failed;
    }
}