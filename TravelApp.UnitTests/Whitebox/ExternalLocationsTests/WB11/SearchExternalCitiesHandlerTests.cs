using FluentAssertions;
using Moq;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.ExternalLocations.SearchExternalCities;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.UnitTests.Whitebox.ExternalLocationsTests.WB11;

public class SearchExternalCitiesHandlerTests
{
    // Test case: WB11-S1
    // Test level: Unit Test
    // Why: Søgningen skal afvises, når begge søgekriterier mangler.
    [Fact]
    public async Task SearchCitiesAsync_WhenSearchCriteriaAreMissing_ShouldRejectSearch()
    {
        // Arrange
        Mock<IExternalLocationsClient> client = new(MockBehavior.Strict);
        SearchExternalCitiesHandler handler = new(client.Object);
        SearchExternalCitiesRequest request = new()
        {
            CityName = null,
            CountryCode = null
        };

        // Act
        Func<Task> act = () => handler.SearchCitiesAsync(request);

        // Assert
        await act.Should().ThrowAsync<TravelAppValidationException>();
    }

    // Test case: WB11-S2
    // Test level: Unit Test
    // Why: En landekode med tre bogstaver skal afvises af længdetjekket.
    [Fact]
    public async Task SearchCitiesAsync_WhenCountryCodeHasThreeLetters_ShouldRejectSearch()
    {
        // Arrange
        Mock<IExternalLocationsClient> client = new(MockBehavior.Strict);
        SearchExternalCitiesHandler handler = new(client.Object);
        SearchExternalCitiesRequest request = new()
        {
            CountryCode = "DNK"
        };

        // Act
        Func<Task> act = () => handler.SearchCitiesAsync(request);

        // Assert
        await act.Should().ThrowAsync<TravelAppValidationException>();
    }

    // Test case: WB11-S3
    // Test level: Unit Test
    // Why: En landekode med to tegn skal afvises, hvis et af tegnene er et tal.
    [Fact]
    public async Task SearchCitiesAsync_WhenTwoCharacterCountryCodeContainsDigit_ShouldRejectSearch()
    {
        // Arrange
        Mock<IExternalLocationsClient> client = new(MockBehavior.Strict);
        SearchExternalCitiesHandler handler = new(client.Object);
        SearchExternalCitiesRequest request = new()
        {
            CountryCode = "D1"
        };

        // Act
        Func<Task> act = () => handler.SearchCitiesAsync(request);

        // Assert
        await act.Should().ThrowAsync<TravelAppValidationException>();
    }

    // Test case: WB11-S4
    // Test level: Unit Test
    // Why: Et bynavn med et tal skal afvises.
    [Fact]
    public async Task SearchCitiesAsync_WhenCityNameContainsDigit_ShouldRejectSearch()
    {
        // Arrange
        Mock<IExternalLocationsClient> client = new(MockBehavior.Strict);
        SearchExternalCitiesHandler handler = new(client.Object);
        SearchExternalCitiesRequest request = new()
        {
            CityName = "Berlin1",
            CountryCode = "DE"
        };

        // Act
        Func<Task> act = () => handler.SearchCitiesAsync(request);

        // Assert
        await act.Should().ThrowAsync<TravelAppValidationException>();
    }

    // Test case: WB11-S5
    // Test level: Unit Test
    // Why: Handleren skal returnere en tom liste, når klienten returnerer null.
    [Fact]
    public async Task SearchCitiesAsync_WhenExternalClientReturnsNull_ShouldReturnEmptyList()
    {
        // Arrange
        Mock<IExternalLocationsClient> client = new(MockBehavior.Strict);
        client.Setup(externalClient => externalClient.SearchCitiesAsync("Berlin", "DE")).ReturnsAsync((List<ExternalCityDTO>?)null);

        SearchExternalCitiesHandler handler = new(client.Object);
        SearchExternalCitiesRequest request = new()
        {
            CityName = "Berlin",
            CountryCode = "DE"
        };

        // Act
        List<ExternalCityDTO> actualCities = await handler.SearchCitiesAsync(request);

        // Assert
        actualCities.Should().BeEmpty();
    }
}