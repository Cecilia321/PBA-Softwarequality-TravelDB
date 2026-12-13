using System.Security.Claims;
using TravelApp.BusinessLogic.Auth;

namespace TravelApp.API.Auth;

/// <summary>Provides information about the currently authenticated user.</summary>
public class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    /// <summary>Gets the identifier of the authenticated user.</summary>
    public int UserId
    {
        get
        {
            string? userId = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int id) || id <= 0)
            {
                throw new UnauthorizedAccessException("Brugeren er ikke logget ind.");
            }

            return id;
        }
    }

    /// <summary>Gets the name of the authenticated user.</summary>
    public string UserName
    {
        get
        {
            string? userName = httpContextAccessor.HttpContext?.User.Identity?.Name;

            if (string.IsNullOrEmpty(userName))
            {
                throw new UnauthorizedAccessException("Brugeren er ikke logget ind.");
            }

            return userName;
        }
    }

    /// <summary>Gets whether the authenticated user is an administrator.</summary>
    public bool IsAdmin => httpContextAccessor.HttpContext?.User.IsInRole("Admin") == true;
}