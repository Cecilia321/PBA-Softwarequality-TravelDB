using System.Security.Claims;
using FluentAssertions;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.Handlers.Accounts.Login;

namespace TravelApp.UnitTests.Whitebox.AuthTests.WB03;

/// <summary>
/// WB03-S1
/// </summary>
public class LoginCookieSignInHelperTests
{
    // Test case: WB03-S1
    // Test level: Unit Test
    // Why: Forskellen mellem en almindelig bruger og en administrator er, om sessionen får administrator-rollen. Hjælperen er ren, så vi kan se rollen uden cookie eller controller.
    [Fact]
    public void BuildSessionUserFromSuccessfulLogin_WhenComparingRegularUserAndAdmin_ShouldOnlyGiveAdminTheAdminRole()
    {
        LoginResponse regularUser = new LoginResponse
        {
            UserId = 7,
            UserName = "Anna123",
            IsAdmin = false
        };

        LoginResponse adminUser = new LoginResponse
        {
            UserId = 1,
            UserName = "Admin1",
            IsAdmin = true
        };

        ClaimsPrincipal regularSession = LoginCookieSignInHelper.BuildSessionUserFromSuccessfulLogin(regularUser);
        ClaimsPrincipal adminSession = LoginCookieSignInHelper.BuildSessionUserFromSuccessfulLogin(adminUser);

        regularSession.IsInRole("Admin").Should().BeFalse();
        adminSession.IsInRole("Admin").Should().BeTrue();
    }
}
