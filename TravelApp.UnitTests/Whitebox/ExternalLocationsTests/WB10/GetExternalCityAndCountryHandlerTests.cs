using FluentAssertions;
using Moq;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.ExternalLocations.GetExternalCityAndCountry;
using TravelApp.BusinessLogic.Interfaces.ExternalApiInterfaces;

namespace TravelApp.UnitTests.Whitebox.ExternalLocationsTests.WB10;

/// <summary>
/// WB10-S1: Invalid external city ID.
/// WB10-S2: Covered by CreateTripHandlerTests (WB05-S2).
/// WB10-S3: City exists, but its country does not exist.
/// WB10-S4: Continent resolution for North America and South America.
/// </summary>
public class GetExternalCityAndCountryHandlerTests
{
    private readonly Mock<IExternalLocationsClient> _locationsStub;
    private readonly GetExternalCityAndCountryHandler _handler;

    public GetExternalCityAndCountryHandlerTests()
    {
        _locationsStub = new Mock<IExternalLocationsClient>(MockBehavior.Strict);

        _handler = new GetExternalCityAndCountryHandler(_locationsStub.Object);
    }

    // Test case: ......... WB10-S1
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Dummy (Strict)
    // Why: ............... Et ugyldigt by-ID skal afvises, inden der foretages et opslag i det eksterne API.
    [Fact]
    public async Task GetExternalCityAndCountryFromId_WhenCityIdIsZero_ShouldThrowValidationException()
    {
        // Arrange
        int externalCityId = 0;

        // Act
        Func<Task> act = () => _handler.GetExternalCityAndCountryFromId(externalCityId);

        // Assert
        await act.Should().ThrowExactlyAsync<TravelAppValidationException>();
    }

    // Test case: ......... WB10-S3
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Stub
    // Why: ............... Geografiske data må ikke importeres, hvis byen findes, men det tilhørende land mangler.
    [Fact]
    public async Task GetExternalCityAndCountryFromId_WhenCountryDoesNotExist_ShouldThrowNotFoundException()
    {
        // Arrange
        int externalCityId = 2618425;
        string countryCode = "DK";

        ExternalCityDTO city = new ExternalCityDTO
        {
            ExternalCityId = externalCityId,
            Name = "Copenhagen",
            CountryCode = countryCode
        };

        _locationsStub.Setup(locations => locations.GetCityByIdAsync(externalCityId)).ReturnsAsync(city);
        _locationsStub.Setup(locations => locations.GetCountryByCodeAsync(countryCode)).ReturnsAsync((ExternalCountryDTO?)null);

        // Act
        Func<Task> act = () => _handler.GetExternalCityAndCountryFromId(externalCityId);

        // Assert
        await act.Should().ThrowExactlyAsync<TravelAppNotFoundException>();
    }

    // Test case: ......... WB10-S4
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Stub
    // Why: ............... Regionen Americas skal opdeles i North America og South America ud fra landets subregion.
    [Theory]
    [InlineData(3469058, "Brasília", "BR", "Brazil", "South America", "South America")]
    [InlineData(6094817, "Ottawa", "CA", "Canada", "Northern America", "North America")]
    public async Task GetExternalCityAndCountryFromId_WhenRegionIsAmericas_ShouldReturnCorrectContinent(
        int externalCityId, string cityName, string countryCode, string countryName, string subregion, string expectedContinent)
    {
        // Arrange
        ExternalCityDTO city = new ExternalCityDTO
        {
            ExternalCityId = externalCityId,
            Name = cityName,
            CountryCode = countryCode
        };

        ExternalCountryDTO country = new ExternalCountryDTO
        {
            Alpha2Code = countryCode,
            Name = countryName,
            Region = "Americas",
            Subregion = subregion
        };

        _locationsStub.Setup(locations => locations.GetCityByIdAsync(externalCityId)).ReturnsAsync(city);
        _locationsStub.Setup(locations => locations.GetCountryByCodeAsync(countryCode)).ReturnsAsync(country);

        // Act
        ImportedCityDTO actualCity = await _handler.GetExternalCityAndCountryFromId(externalCityId);

        // Assert
        actualCity.ContinentName.Should().Be(expectedContinent);
    }
}