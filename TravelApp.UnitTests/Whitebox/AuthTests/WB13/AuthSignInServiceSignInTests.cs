using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TravelApp.API.Auth;

namespace TravelApp.UnitTests.Whitebox.AuthTests.WB13;

/// <summary>
/// Tests WB13-S1: Sign-in without an active HTTP context.
/// Uses the Classical approach with real dependencies.
/// </summary>
public class AuthSignInServiceSignInTests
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

        ClaimsPrincipal sessionUser = new ClaimsPrincipal(
            new ClaimsIdentity());

        // Act
        Func<Task> signInAction = () => authSignInService.SignInAsync(sessionUser);

        // Assert
        await signInAction.Should().ThrowExactlyAsync<InvalidOperationException>();
    }
}