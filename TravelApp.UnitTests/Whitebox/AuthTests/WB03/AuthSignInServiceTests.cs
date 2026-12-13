using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TravelApp.API.Auth;

namespace TravelApp.UnitTests.Whitebox.AuthTests.WB03;

/// <summary>
/// WB03-S2
/// </summary>
public class AuthSignInServiceTests
{
    // Test case: WB03-S2
    // Test level: Unit Test
    // Why: Sessionen oprettes kun, når sign-in-servicen bliver kaldt. Authentication er en Mock, så vi kan se, at der ikke er en session, før det sker.
    [Fact]
    public async Task SignInAsync_WhenNotCalled_ShouldNotCreateASession()
    {
        Mock<IAuthenticationService> authentication = new Mock<IAuthenticationService>();
        authentication
            .Setup(service => service.SignInAsync(
                It.IsAny<HttpContext>(),
                It.IsAny<string?>(),
                It.IsAny<ClaimsPrincipal>(),
                It.IsAny<AuthenticationProperties?>()))
            .Returns(Task.CompletedTask);

        ServiceCollection services = new ServiceCollection();
        services.AddSingleton(authentication.Object);

        DefaultHttpContext httpContext = new DefaultHttpContext
        {
            RequestServices = services.BuildServiceProvider()
        };

        Mock<IHttpContextAccessor> httpContextAccessor = new Mock<IHttpContextAccessor>();
        httpContextAccessor.Setup(accessor => accessor.HttpContext).Returns(httpContext);

        AuthSignInService authSignIn = new AuthSignInService(httpContextAccessor.Object);

        authentication.Verify(service => service.SignInAsync(
            It.IsAny<HttpContext>(),
            It.IsAny<string?>(),
            It.IsAny<ClaimsPrincipal>(),
            It.IsAny<AuthenticationProperties?>()), Times.Never);

        ClaimsPrincipal sessionUser = new ClaimsPrincipal(new ClaimsIdentity());
        await authSignIn.SignInAsync(sessionUser);

        authentication.Verify(service => service.SignInAsync(
            httpContext,
            It.IsAny<string?>(),
            sessionUser,
            It.IsAny<AuthenticationProperties?>()), Times.Once);
    }
}
