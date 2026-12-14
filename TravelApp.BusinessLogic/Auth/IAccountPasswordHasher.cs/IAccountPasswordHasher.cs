namespace TravelApp.BusinessLogic.Auth.IAccountPasswordHasher.cs;

/// <summary> Provides methods for hashing and verifying account passwords. </summary>
public interface IAccountPasswordHasher
{
    /// <summary> Hashes a password. </summary>
    string Hash(string password);
    /// <summary> Verifies whether a password matches the specified hash. </summary>
    bool Verify(string? passwordHash, string password);
}