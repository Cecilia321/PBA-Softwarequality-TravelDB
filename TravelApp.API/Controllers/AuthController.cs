using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelApp.API.Auth;
using TravelApp.API.ExceptionFilters;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.Handlers.Accounts.Login;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;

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

        RegisterResponse response = new RegisterResponse
        {
            UserId = userId
        };

        return Created($"api/users/{userId}", response);
    }

    /// <summary> Authenticates a user and signs them in. </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request, [FromServices] LoginHandler loginHandler, [FromServices] IAuthSignInService authSignIn)
    {
        LoginCookieSignInHelper.EnsureNotAlreadySignedIn(User);

        LoginResponse user = await loginHandler.LoginAsync(request);

        ClaimsPrincipal sessionUser = LoginCookieSignInHelper.BuildSessionUserFromSuccessfulLogin(user);

        await authSignIn.SignInAsync(sessionUser);

        return Ok(user);
    }

    /// <summary> Gets the authenticated user's ID and user name. </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(CurrentUserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<CurrentUserResponse> Me([FromServices] ICurrentUser currentUser)
    {
        CurrentUserResponse response = new CurrentUserResponse
        {
            UserId = currentUser.UserId,
            UserName = currentUser.UserName,
            IsAdmin = currentUser.IsAdmin
        };

        return Ok(response);
    }

    /// <summary> Signs out the authenticated user. </summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout([FromServices] IAuthSignInService authSignIn)
    {
        await authSignIn.SignOutAsync();

        return NoContent();
    }
}