using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TravelApp.API.Auth;

namespace TravelApp.UnitTests.Whitebox.AuthTests.WB02;

/// <summary>
/// WB02-S1: Missing HTTP context.
/// WB02-S2: Missing NameIdentifier claim.
/// WB02-S3: Empty or non-numeric user ID.
/// WB02-S4: Zero or negative user ID.
/// </summary>
public class CurrentUserTests
{
    private readonly HttpContextAccessor _httpContextAccessor;
    private readonly CurrentUser _currentUser;

    public CurrentUserTests()
    {
        _httpContextAccessor = new HttpContextAccessor();
        _currentUser = new CurrentUser(_httpContextAccessor);
    }

    // Test case: ......... WB02-S1
    // Test level: ........ Unit Test
    // Layer: ............. Presentation
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Ingen
    // Why: ............... Bruger-ID må ikke kunne hentes uden en aktiv HttpContext. Tilgangen er Classical.
    [Fact]
    public void UserId_WhenHttpContextIsMissing_ShouldThrowUnauthorizedAccessException()
    {
        // Arrange
        _httpContextAccessor.HttpContext = null;

        // Act
        Action act = () =>
        {
            int retrievedUserId = _currentUser.UserId;
        };
        // Assert
        act.Should().ThrowExactly<UnauthorizedAccessException>();
    }

    // Test case: ......... WB02-S2
    // Test level: ........ Unit Test
    // Layer: ............. Presentation
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Ingen
    // Why: ............... Bruger-ID må ikke kunne hentes, hvis sessionen mangler det nødvendige claim. Tilgangen er Classical.
    [Fact]
    public void UserId_WhenNameIdentifierClaimIsMissing_ShouldThrowUnauthorizedAccessException()
    {
        // Arrange
        ClaimsIdentity claimsIdentity = new ClaimsIdentity();
        ClaimsPrincipal sessionUser = new ClaimsPrincipal(claimsIdentity);

        DefaultHttpContext httpContext = new DefaultHttpContext
        {
            User = sessionUser
        };

        _httpContextAccessor.HttpContext = httpContext;

        // Act
        Action act = () =>
        {
            int retrievedUserId = _currentUser.UserId;
        };

        // Assert
        act.Should().ThrowExactly<UnauthorizedAccessException>();
    }

    // Test case: ......... WB02-S3, WB02-S4
    // Test level: ........ Unit Test
    // Layer: ............. Presentation
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Ingen
    // Why: ............... Ugyldige bruger-ID'er må ikke accepteres som en gyldig brugeridentitet. Tilgangen er Classical.
    [Theory]
    [InlineData("abc")] // WB02-S3
    [InlineData("")]    // WB02-S3
    [InlineData("0")]   // WB02-S4
    [InlineData("-1")]  // WB02-S4
    public void UserId_WhenNameIdentifierClaimIsInvalid_ShouldThrowUnauthorizedAccessException(string userId)
    {
        // Arrange
        Claim userIdClaim = new Claim(ClaimTypes.NameIdentifier, userId);

        List<Claim> claims = new List<Claim>
        {
            userIdClaim
        };

        ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims);
        ClaimsPrincipal sessionUser = new ClaimsPrincipal(claimsIdentity);

        DefaultHttpContext httpContext = new DefaultHttpContext
        {
            User = sessionUser
        };

        _httpContextAccessor.HttpContext = httpContext;

        // Act
        Action act = () =>
        {
            int retrievedUserId = _currentUser.UserId;
        };

        // Assert
        act.Should().ThrowExactly<UnauthorizedAccessException>();
    }
}