using FluentAssertions;
using System.Security.Claims;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.Handlers.Accounts.Login;

namespace TravelApp.UnitTests.Whitebox.AuthTests.WB03;

/// <summary>
/// WB03-S1: Administrator role assignment during session creation.
/// </summary>
public class LoginCookieSignInHelperTests
{
    // Test case: ......... WB03-S1
    // Test level: ........ Unit Test
    // Layer: ............. Presentation
    // Testing Approach: .. Classical
    // Verification: ...... Output-based Verification
    // Test Doubles: ...... Ingen
    // Why: ............... Verificerer, at administratorer får den nødvendige Admin-rolle i deres session. Tilgangen er Classical.
    [Fact]
    public void BuildSessionUserFromSuccessfulLogin_WhenUserIsAdmin_ShouldIncludeAdminRole()
    {
        // Arrange
        LoginResponse loginResponse = new LoginResponse
        {
            UserId = 10,
            UserName = "AdminUser",
            IsAdmin = true
        };

        // Act
        ClaimsPrincipal sessionUser = LoginCookieSignInHelper.BuildSessionUserFromSuccessfulLogin(loginResponse);

        // Assert
        sessionUser.IsInRole("Admin").Should().BeTrue();
    }
}