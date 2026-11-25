using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelApp.BusinessLogic.Handlers.Accounts.Login;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;

namespace TravelApp.API.Controllers;

/// <summary> Controller for handling authentication-related requests. </summary>
[ApiController]
[Route("api/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AuthController(RegisterHandler registerHandler, LoginHandler loginHandler) : ControllerBase
{
    /// <summary> Registers a new user account. </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        int userId = await registerHandler.RegisterAsync(request);
        return StatusCode(StatusCodes.Status201Created, new { UserId = userId });
    }

    /// <summary> Authenticates a user and signs them in. </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return Conflict(new { Error = "Log ud før du logger ind igen." });
        }

        var user = await loginHandler.LoginAsync(request);
        if (user is null)
        {
            return Unauthorized(new { Error = "Ugyldigt brugernavn eller adgangskode." });
        }

        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString(CultureInfo.InvariantCulture)),
            new Claim(ClaimTypes.Name, user.UserName)
        ], CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return Ok(user);
    }

    /// <summary> Gets the authenticated user's ID and user name. </summary>
    [HttpGet("me")]
    [Authorize]
    public IActionResult Me()
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!, CultureInfo.InvariantCulture);

        return Ok(new { UserId = userId, UserName = User.Identity!.Name });
    }

    /// <summary> Signs out the authenticated user. </summary>
    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return NoContent();
    }
}