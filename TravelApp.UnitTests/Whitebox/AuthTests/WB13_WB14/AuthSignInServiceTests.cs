using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TravelApp.API.Auth;

namespace TravelApp.UnitTests.Whitebox.AuthTests.WB13_WB14;

/// <summary>
/// WB13-S1: Sign-in without an active HTTP context.
/// WB14-S1: Sign-out without an active HTTP context.
/// </summary>
public class AuthSignInServiceTests
{
    private readonly HttpContextAccessor _httpContextAccessor;
    private readonly AuthSignInService _authSignInService;

    public AuthSignInServiceTests()
    {
        _httpContextAccessor = new HttpContextAccessor();

        _authSignInService = new AuthSignInService(_httpContextAccessor);
    }

    // Test case: ......... WB13-S1
    // Test level: ........ Unit Test
    // Layer: ............. Presentation
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Ingen
    // Why: ............... Login skal afvises, hvis der ikke findes en aktiv HttpContext. Tilgangen er Classical.
    [Fact]
    public async Task SignInAsync_WhenHttpContextIsMissing_ShouldThrowInvalidOperationException()
    {
        // Arrange
        _httpContextAccessor.HttpContext = null;

        ClaimsIdentity claimsIdentity = new ClaimsIdentity();
        ClaimsPrincipal sessionUser = new ClaimsPrincipal(claimsIdentity);

        // Act
        Func<Task> act = () => _authSignInService.SignInAsync(sessionUser);

        // Assert
        await act.Should().ThrowExactlyAsync<InvalidOperationException>();
    }

    // Test case: ......... WB14-S1
    // Test level: ........ Unit Test
    // Layer: ............. Presentation
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Ingen
    // Why: ............... Logout skal afvises, hvis der ikke findes en aktiv HttpContext. Tilgangen er Classical.
    [Fact]
    public async Task SignOutAsync_WhenHttpContextIsMissing_ShouldThrowInvalidOperationException()
    {
        // Arrange
        _httpContextAccessor.HttpContext = null;

        // Act
        Func<Task> act = () => _authSignInService.SignOutAsync();

        // Assert
        await act.Should().ThrowExactlyAsync<InvalidOperationException>();
    }
}