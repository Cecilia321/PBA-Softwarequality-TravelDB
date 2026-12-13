using System.Security.Claims;

namespace TravelApp.API.Auth;

/// <summary>Signs users in and out using the configured cookie authentication scheme.</summary>
public interface IAuthSignInService
{
    /// <summary>Issues an authentication cookie for the given principal.</summary>
    /// <param name="principal">The authenticated user principal.</param>
    Task SignInAsync(ClaimsPrincipal principal);

    /// <summary>Clears the current user's authentication cookie.</summary>
    Task SignOutAsync();
}