using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TravelApp.API.Auth;

namespace TravelApp.UnitTests.Whitebox.AuthTests.WB13_WB14;
/// <summary>
/// Tests WB13-S1: Sign-in without an active HTTP context.
/// Tests WB14-S1: Sign-out without an active HTTP context.
/// Uses the Classical approach with real dependencies.
/// </summary>
public class AuthSignInServiceTests
{
    // Test case: WB13-S1
    // Test level: Unit Test
    // Why: Dækker exception-grenen ved login uden en aktiv HttpContext.
    [Fact]
    public async Task SignInAsync_WhenHttpContextIsMissing_ShouldThrowInvalidOperationException()
    {
        // Arrange
        HttpContextAccessor httpContextAccessor = new HttpContextAccessor
        {
            HttpContext = null
        };

        AuthSignInService authSignInService = new AuthSignInService(httpContextAccessor);
        ClaimsIdentity claimsIdentity = new ClaimsIdentity();
        ClaimsPrincipal sessionUser = new ClaimsPrincipal(claimsIdentity);

        // Act
        Func<Task> signInAction = () => authSignInService.SignInAsync(sessionUser);

        // Assert
        await signInAction.Should().ThrowExactlyAsync<InvalidOperationException>();
    }

    // Test case: WB14-S1
    // Test level: Unit Test
    // Why: Dækker exception-grenen ved logout uden en aktiv HttpContext.
    [Fact]
    public async Task SignOutAsync_WhenHttpContextIsMissing_ShouldThrowInvalidOperationException()
    {
        // Arrange
        HttpContextAccessor httpContextAccessor = new HttpContextAccessor
        {
            HttpContext = null
        };

        AuthSignInService authSignInService = new AuthSignInService(httpContextAccessor);

        // Act
        Func<Task> signOutAction = () => authSignInService.SignOutAsync();

        // Assert
        await signOutAction.Should().ThrowExactlyAsync<InvalidOperationException>();
    }
}