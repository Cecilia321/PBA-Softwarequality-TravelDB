using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelApp.BusinessLogic.Handlers.Accounts.Login;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;
using TravelApp.API.ExceptionFilters;
using TravelApp.BusinessLogic.DTOs.Accounts;

namespace TravelApp.API.Controllers;

/// <summary> Controller for handling authentication-related requests. </summary>
[ApiController]
[Route("api/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AuthController : ControllerBase
{
    /// <summary> Registers a new user account. </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegisterResponse>> Register([FromBody] RegisterRequest request, [FromServices] RegisterHandler registerHandler)
    {
        int userId = await registerHandler.RegisterAsync(request);

        return StatusCode(StatusCodes.Status201Created, new RegisterResponse
        {
            UserId = userId
        });
    }

    /// <summary> Authenticates a user and signs them in. </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request, [FromServices] LoginHandler loginHandler)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return Conflict(new ErrorResponse
            {
                Error = "Log ud før du logger ind igen."
            });
        }

        var user = await loginHandler.LoginAsync(request);

        if (user is null)
        {
            return Unauthorized(new ErrorResponse
            {
                Error = "Ugyldigt brugernavn eller adgangskode."
            });
        }

        List<Claim> claims =
        [
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString(CultureInfo.InvariantCulture)),
            new Claim(ClaimTypes.Name, user.UserName)
        ];

        bool userIsAdmin = user.IsAdmin;
        if (userIsAdmin)
        {
            claims.Add(new Claim(ClaimTypes.Role, "Admin"));
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));

        return Ok(user);
    }
    /// <summary> Gets the authenticated user's ID and user name. </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(CurrentUserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<CurrentUserResponse> Me()
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!, CultureInfo.InvariantCulture);

        bool userIsAdmin = User.IsInRole("Admin");

        return Ok(new CurrentUserResponse
        {
            UserId = userId,
            UserName = User.Identity!.Name!,
            IsAdmin = userIsAdmin
        });
    }

    /// <summary> Signs out the authenticated user. </summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();

        return NoContent();
    }
}