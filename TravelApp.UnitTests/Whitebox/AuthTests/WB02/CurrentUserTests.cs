using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TravelApp.API.Auth;

namespace TravelApp.UnitTests.Whitebox.AuthTests.WB02
{
    // Classical Approach (Sociable Unit Test).
    // Uses real dependencies and verifies observable behaviour.
    public class CurrentUserTests
    {
        // WB02-1: Test that UserId throws UnauthorizedAccessException when HttpContext is null
        [Fact]
        public void UserId_WhenHttpContextIsMissing_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            HttpContextAccessor accessor = new()
            {
                HttpContext = null
            };

            CurrentUser currentUser = new(accessor);

            // Act
            Action act = () => _ = currentUser.UserId;

            // Assert
            act.Should().ThrowExactly<UnauthorizedAccessException>();
        }

        // WB02-2: Test that UserId throws UnauthorizedAccessException when NameIdentifier claim is missing
        [Fact]
        public void UserId_WhenClaimIsMissing_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            HttpContextAccessor accessor = new()
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity())
                }
            };

            CurrentUser currentUser = new(accessor);

            // Act
            Action act = () => _ = currentUser.UserId;

            // Assert
            act.Should().ThrowExactly<UnauthorizedAccessException>();
        }

        // WB02-S3 & WB02-S4: Invalid user ID
        [Theory]
        [InlineData("abc")] // WB02-S3: Non-numeric user ID
        [InlineData("")]    // WB02-S3: Empty user ID
        [InlineData("0")]   // WB02-S4: Zero user ID
        [InlineData("-1")]  // WB02-S4: Negative user ID
        public void UserId_WhenClaimIsInvalid_ThrowsUnauthorizedAccessException(string userId)
        {
            // Arrange
            HttpContextAccessor accessor = new()
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                new Claim(ClaimTypes.NameIdentifier, userId)
            }))
                }
            };

            CurrentUser currentUser = new(accessor);

            // Act
            Action act = () => _ = currentUser.UserId;

            // Assert
            act.Should().ThrowExactly<UnauthorizedAccessException>();
        }

        // WB02-S5: Valid user ID
        [Fact]
        public void UserId_WhenClaimIsValid_ReturnsUserId()
        {
            // Arrange
            int expectedUserId = 42;

            HttpContextAccessor accessor = new()
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                new Claim(ClaimTypes.NameIdentifier, expectedUserId.ToString())
            }))
                }
            };

            CurrentUser currentUser = new CurrentUser(accessor);

            // Act
            int actualUserId = currentUser.UserId;

            // Assert
            actualUserId.Should().Be(expectedUserId);
        }
    }
}