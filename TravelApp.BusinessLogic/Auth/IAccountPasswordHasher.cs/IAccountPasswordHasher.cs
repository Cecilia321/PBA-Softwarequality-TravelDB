namespace TravelApp.BusinessLogic.Auth;

public interface IAccountPasswordHasher
{
    string Hash(string password);
    bool Verify(string? passwordHash, string password);
}