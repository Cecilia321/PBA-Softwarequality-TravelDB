using FluentAssertions;
using Microsoft.AspNetCore.Http;
using TravelApp.API.Auth;

namespace TravelApp.UnitTests.Whitebox.AuthTests.WB14;

/// <summary>
/// Tests WB14-S1: Sign-out without an active HTTP context.
/// Uses the Classical approach with real dependencies.
/// </summary>
public class AuthSignInServiceSignOutTests
{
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