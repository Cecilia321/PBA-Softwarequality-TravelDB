using FluentAssertions;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Users;
using TravelApp.BusinessLogic.Handlers.Users.GetUserProfile;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.UnitTests.Blackbox.UsersTests;

public class GetUserProfileHandlerTests
{
    // Handleren skal medtage repositoryets antal besøgte lande på profilen.
    [Fact]
    public async Task GetUserProfileAsync_WhenRepositoryReturnsProfile_ShouldExposeVisitedCountryCount()
    {
        // Arrange
        const int userId = 15;
        const int expectedCountryCount = 3;
        var users = new Mock<IUserRepository>();
        var currentUser = new Mock<ICurrentUser>();

        currentUser.Setup(user => user.UserId).Returns(userId);
        users.Setup(repo => repo.GetProfileAsync(userId)).ReturnsAsync(new UserProfileDTO
            {
                UserId = userId,
                VisitedCountryCount = expectedCountryCount
            });

        var handler = new GetUserProfileHandler(users.Object, currentUser.Object);

        // Act
        UserProfileResponse profile = await handler.GetUserProfileAsync(userId);

        // Assert
        profile.VisitedCountryCount.Should().Be(expectedCountryCount);
    }
}