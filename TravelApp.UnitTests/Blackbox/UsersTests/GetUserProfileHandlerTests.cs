using FluentAssertions;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Users;
using TravelApp.BusinessLogic.Handlers.Users.GetUserProfile;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.UnitTests.Blackbox.UsersTests;

public class GetUserProfileHandlerTests
{
    // P23: Profilen skal vise det antal besøgte lande, repositoryet returnerer.
    // Testen kontrollerer, at både nul og et positivt antal kommer med i svaret.
    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public async Task GetUserProfileAsync_WhenRepositoryReturnsProfile_ShouldExposeVisitedCountryCount(int visitedCountryCount)
    {
        // Arrange
        const int userId = 15;
        var users = new Mock<IUserRepository>();
        var currentUser = new Mock<ICurrentUser>();
        currentUser.Setup(user => user.UserId).Returns(userId);

        users.Setup(repo => repo.GetProfileAsync(userId)).ReturnsAsync(new UserProfileDTO
            {
                UserId = userId,
                VisitedCountryCount = visitedCountryCount
            });

        var handler = new GetUserProfileHandler(users.Object, currentUser.Object);

        // Act
        UserProfileResponse result = await handler.GetUserProfileAsync(userId);

        // Assert
        result.VisitedCountryCount.Should().Be(visitedCountryCount);
    }
}