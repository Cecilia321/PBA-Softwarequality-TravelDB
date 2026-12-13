using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Accounts.Login;

namespace TravelApp.API.Auth;

/// <summary>Cookie sign-in preconditions and session identity for a successful login.</summary>
public static class LoginCookieSignInHelper
{
    /// <summary>Ensures the user is not already signed in before starting a new login.</summary>
    /// <param name="user">The principal for the current HTTP request.</param>
    /// <exception cref="TravelAppConflictException">Thrown when the user already has an active session.</exception>
    public static void EnsureNotAlreadySignedIn(ClaimsPrincipal user)
    {
        bool userIsAlreadyAuthenticated = user.Identity?.IsAuthenticated == true;

        if (userIsAlreadyAuthenticated is true)
        {
            throw new TravelAppConflictException("Log ud før du logger ind igen.");
        }
    }

    /// <summary>Builds the cookie session identity from a successful login result.</summary>
    /// <param name="login">The authenticated user returned from the login handler.</param>
    /// <returns>The principal to pass to cookie sign-in.</returns>
    public static ClaimsPrincipal BuildSessionUserFromSuccessfulLogin(LoginResponse login)
    {
        Claim nameIdentifierClaim = new Claim(ClaimTypes.NameIdentifier, login.UserId.ToString(CultureInfo.InvariantCulture));
        Claim nameClaim = new Claim(ClaimTypes.Name, login.UserName);

        List<Claim> claims = new List<Claim>();
        claims.Add(nameIdentifierClaim);
        claims.Add(nameClaim);

        if (login.IsAdmin is true)
        {
            Claim adminClaim = new Claim(ClaimTypes.Role, "Admin");
            claims.Add(adminClaim);
        }

        ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        ClaimsPrincipal sessionUser = new ClaimsPrincipal(identity);

        return sessionUser;
    }
}