using FluentAssertions;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Handlers.Locations.GetVisitedCountries;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.UnitTests.Blackbox.UsersTests;

public class GetVisitedCountriesHandlerTests
{
    // Handleren skal bevare landets ID, navn og kontinent-ID i svaret.
    [Fact]
    public async Task GetVisitedCountriesAsync_WhenRepositoryReturnsCountry_ShouldPreserveCountryDetails()
    {
        // Arrange
        const int userId = 15;
        var users = new Mock<IUserRepository>();
        var currentUser = new Mock<ICurrentUser>();

        var expectedCountries = new List<VisitedCountryDTO>
        {
            new() { Id = 7, Name = "Danmark", ContinentId = 2 }
        };

        currentUser.Setup(user => user.UserId).Returns(userId);
        users.Setup(repo => repo.UserExistsAsync(userId)).ReturnsAsync(true);
        users.Setup(repo => repo.GetVisitedCountriesAsync(userId)).ReturnsAsync(expectedCountries);

        var handler = new GetVisitedCountriesHandler(users.Object, currentUser.Object);

        // Act
        var actualCountries = await handler.GetVisitedCountriesAsync(userId);

        // Assert
        actualCountries.Should().BeEquivalentTo(expectedCountries);
    }
}