using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace TravelApp.API.Auth;

/// <summary>Cookie sign-in and sign-out using the current HTTP context.</summary>
public sealed class AuthSignInService : IAuthSignInService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    /// <summary>Initializes a new instance of the <see cref="AuthSignInService"/> class.</summary>
    /// <param name="httpContextAccessor">Access to the current request context.</param>
    public AuthSignInService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    /// <inheritdoc />
    public Task SignInAsync(ClaimsPrincipal principal)
    {
        HttpContext? httpContext = _httpContextAccessor.HttpContext;

        if (httpContext is null)
        {
            throw new InvalidOperationException("Sign-in requires an active HTTP request.");
        }

        return httpContext.SignInAsync(principal);
    }

    /// <inheritdoc />
    public Task SignOutAsync()
    {
        HttpContext? httpContext = _httpContextAccessor.HttpContext;

        if (httpContext is null)
        {
            throw new InvalidOperationException("Sign-out requires an active HTTP request.");
        }

        return httpContext.SignOutAsync();
    }
}