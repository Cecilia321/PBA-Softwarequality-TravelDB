using FluentAssertions;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Handlers.Locations.GetVisitedCities;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.UnitTests.Blackbox.UsersTests.P22;

public class GetVisitedCitiesHandlerTests
{
    // Handleren skal bevare ID, navn og land for begge Paris-byer.
    [Fact]
    public async Task GetVisitedCitiesAsync_WhenCitiesShareName_ShouldPreserveBothCityIdentities()
    {
        // Arrange
        const int userId = 15;
        var users = new Mock<IUserRepository>();
        var currentUser = new Mock<ICurrentUser>();

        var expectedCities = new List<VisitedCityDTO>
        {
            new() { Id = 3, Name = "Paris", Country = "Frankrig" },
            new() { Id = 4, Name = "Paris", Country = "USA" }
        };

        currentUser.Setup(user => user.UserId).Returns(userId);
        users.Setup(repo => repo.UserExistsAsync(userId)).ReturnsAsync(true);
        users.Setup(repo => repo.GetVisitedCitiesAsync(userId)).ReturnsAsync(expectedCities);

        var handler = new GetVisitedCitiesHandler(users.Object, currentUser.Object);

        // Act
        var actualCities = await handler.GetVisitedCitiesAsync(userId);

        // Assert
        actualCities.Should().BeEquivalentTo(expectedCities);
    }
}