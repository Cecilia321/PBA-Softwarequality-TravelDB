using FluentAssertions;
using Moq;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.UnitTests.Whitebox.ExternalLocationsTests.WB10;

public class GetExternalCityAndCountryHandlerTests
{
    // Test case: WB10-S1
    // Test level: Unit Test
    // Why: Et by-ID på 0 skal afvises, før handleren foretager et opslag.
    [Fact]
    public async Task GetExternalCityAndCountryFromId_WhenCityIdIsZero_ShouldRejectId()
    {
        // Arrange
        int externalCityId = 0;
        Mock<IExternalLocationsClient> client = new(MockBehavior.Strict);
        GetExternalCityAndCountryHandler handler = new(client.Object);

        // Act
        Func<Task> act = () => handler.GetExternalCityAndCountryFromId(externalCityId);

        // Assert
        await act.Should().ThrowExactlyAsync<TravelAppValidationException>();
    }

    // Test case: WB10-S2
    // Test level: Unit Test
    // Why: Dækket af WB05-S2, hvor klienten returnerer null for byen,
    // og opslagshandleren kaster TravelAppNotFoundException.

    // Test case: WB10-S3
    // Test level: Unit Test
    // Why: Handleren skal give en not-found-fejl, når byen findes, men landet mangler.
    [Fact]
    public async Task GetExternalCityAndCountryFromId_WhenCountryIsMissing_ShouldThrowNotFound()
    {
        // Arrange
        int externalCityId = 2618425;
        ExternalCityDTO city = new()
        {
            ExternalCityId = externalCityId,
            Name = "Copenhagen",
            CountryCode = "DK"
        };

        Mock<IExternalLocationsClient> client = new(MockBehavior.Strict);
        client.Setup(locations => locations.GetCityByIdAsync(externalCityId)).ReturnsAsync(city);
        client.Setup(locations => locations.GetCountryByCodeAsync("DK")).ReturnsAsync((ExternalCountryDTO?)null);

        GetExternalCityAndCountryHandler handler = new(client.Object);

        // Act
        Func<Task> act = () => handler.GetExternalCityAndCountryFromId(externalCityId);

        // Assert
        await act.Should().ThrowExactlyAsync<TravelAppNotFoundException>();
    }

    // Test case: WB10-S4
    // Test level: Unit Test
    // Why: Handleren bruger underregionen til at skelne mellem Sydamerika og Nordamerika.
    [Theory]
    [InlineData(3469058, "Brasília", "BR", "Brazil", "South America", "South America")]
    [InlineData(6094817, "Ottawa", "CA", "Canada", "Northern America", "North America")]
    public async Task GetExternalCityAndCountryFromId_WhenRegionIsAmericas_ShouldReturnExpectedContinent(
        int externalCityId, string cityName, string countryCode, string countryName, string subregion, string expectedContinent)
    {
        // Arrange
        ExternalCityDTO city = new()
        {
            ExternalCityId = externalCityId,
            Name = cityName,
            CountryCode = countryCode
        };
        ExternalCountryDTO country = new()
        {
            Alpha2Code = countryCode,
            Name = countryName,
            Region = "Americas",
            Subregion = subregion
        };

        Mock<IExternalLocationsClient> client = new(MockBehavior.Strict);
        client.Setup(locations => locations.GetCityByIdAsync(externalCityId)).ReturnsAsync(city);
        client.Setup(locations => locations.GetCountryByCodeAsync(countryCode)).ReturnsAsync(country);

        GetExternalCityAndCountryHandler handler = new(client.Object);

        // Act
        ImportedCityDTO actual = await handler.GetExternalCityAndCountryFromId(externalCityId);

        // Assert
        actual.ContinentName.Should().Be(expectedContinent);
    }
}