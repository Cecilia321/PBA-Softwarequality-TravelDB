using FluentAssertions;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Handlers.Locations.GetVisitedCountries;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.UnitTests.Blackbox.UsersTests;

public class GetVisitedCountriesHandlerTests
{
    // P21-T01–T03: Repositoryet finder nul, ét eller tre besøgte lande.
    // Handlerens svar skal bevare hvert lands ID, navn og kontinent-ID.
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(3)]
    public async Task GetVisitedCountriesAsync_WhenRepositoryReturnsCountries_ShouldMapOverview(
        int countryCount)
    {
        // Arrange
        const int userId = 15;
        var users = new Mock<IUserRepository>();
        var currentUser = new Mock<ICurrentUser>();
        currentUser.Setup(user => user.UserId).Returns(userId);
        users.Setup(repo => repo.UserExistsAsync(userId)).ReturnsAsync(true);

        VisitedCountryDTO[] countries =
        [
            new() { Id = 1, ContinentId = 1, Name = "Danmark" },
            new() { Id = 2, ContinentId = 1, Name = "Italien" },
            new() { Id = 3, ContinentId = 1, Name = "Sverige" }
        ];
        List<VisitedCountryDTO> returnedCountries = countries.Take(countryCount).ToList();

        users.Setup(repo => repo.GetVisitedCountriesAsync(userId))
            .ReturnsAsync(returnedCountries);

        var handler = new GetVisitedCountriesHandler(users.Object, currentUser.Object);

        // Act
        List<GetVisitedCountriesResponse> result = await handler.GetVisitedCountriesAsync(userId);

        // Assert
        result.Should().BeEquivalentTo(returnedCountries);
    }
}