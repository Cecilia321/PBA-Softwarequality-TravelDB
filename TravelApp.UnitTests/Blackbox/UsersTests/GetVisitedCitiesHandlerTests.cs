using FluentAssertions;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Handlers.Locations.GetVisitedCities;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.UnitTests.Blackbox.UsersTests;

public class GetVisitedCitiesHandlerTests
{
    public static TheoryData<string, VisitedCityDTO[]> CityCases => new()
    {
        // P22-T01: Brugeren har ingen besøgte byer.
        { "P22-T01", [] },

        // P22-T02: Brugeren har besøgt København.
        { "P22-T02", [new() { Id = 1, Name = "København", Country = "Danmark" }] },

        // P22-T03: Brugeren har besøgt København og Rom.
        {
            "P22-T03",
            [
                new() { Id = 1, Name = "København", Country = "Danmark" },
                new() { Id = 2, Name = "Rom", Country = "Italien" }
            ]
        },

        // P22-T05: To byer hedder Paris og har hvert sit ID og land.
        {
            "P22-T05",
            [
                new() { Id = 3, Name = "Paris", Country = "Frankrig" },
                new() { Id = 4, Name = "Paris", Country = "USA" }
            ]
        }
    };

    // P22-T01–T03 og T05: Handleren skal bevare ID, navn og land for hver by.
    // Begge Paris-byer skal med i svaret, når repositoryet returnerer dem.
    [Theory]
    [MemberData(nameof(CityCases), DisableDiscoveryEnumeration = true)]
    public async Task GetVisitedCitiesAsync_WhenRepositoryReturnsCities_ShouldPreserveCityIdentity(
        string caseId, VisitedCityDTO[] cities)
    {
        // Arrange
        const int userId = 15;
        var users = new Mock<IUserRepository>();
        var currentUser = new Mock<ICurrentUser>();
        currentUser.Setup(user => user.UserId).Returns(userId);
        users.Setup(repo => repo.UserExistsAsync(userId)).ReturnsAsync(true);
        users.Setup(repo => repo.GetVisitedCitiesAsync(userId)).ReturnsAsync(cities.ToList());

        var handler = new GetVisitedCitiesHandler(users.Object, currentUser.Object);

        // Act
        List<GetVisitedCitiesResponse> result = await handler.GetVisitedCitiesAsync(userId);

        // Assert
        result.Should().BeEquivalentTo(cities, because: caseId);
    }
}