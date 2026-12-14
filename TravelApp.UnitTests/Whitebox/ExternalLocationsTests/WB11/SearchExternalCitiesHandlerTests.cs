using FluentAssertions;
using Moq;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.ExternalLocations.SearchExternalCities;
using TravelApp.BusinessLogic.Interfaces.ExternalApiInterfaces;

namespace TravelApp.UnitTests.Whitebox.ExternalLocationsTests.WB11;

/// <summary>
/// WB11-S1: Missing search criteria.
/// WB11-S2: Country code with an invalid length.
/// WB11-S3: Country code containing a digit.
/// WB11-S4: City name containing a digit.
/// WB11-S5: External client returns null instead of a list.
/// </summary>
public class SearchExternalCitiesHandlerTests
{
    private readonly Mock<IExternalLocationsClient> _locationsStub;
    private readonly SearchExternalCitiesHandler _handler;

    public SearchExternalCitiesHandlerTests()
    {
        _locationsStub = new Mock<IExternalLocationsClient>(MockBehavior.Strict);

        _handler = new SearchExternalCitiesHandler(_locationsStub.Object);
    }

    // Test case: ......... WB11-S1
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Dummy (Strict)
    // Why: ............... Søgningen skal afvises, hvis brugeren hverken har angivet et bynavn eller en landekode.
    [Fact]
    public async Task SearchCitiesAsync_WhenSearchCriteriaAreMissing_ShouldThrowValidationException()
    {
        // Arrange
        SearchExternalCitiesRequest request = new SearchExternalCitiesRequest
        {
            CityName = null,
            CountryCode = null
        };

        // Act
        Func<Task> act = () => _handler.SearchCitiesAsync(request);

        // Assert
        await act.Should().ThrowExactlyAsync<TravelAppValidationException>();
    }

    // Test case: ......... WB11-S2, WB11-S3
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Dummy (Strict)
    // Why: ............... Landekoden skal bestå af præcis to bogstaver, så både længde og tegn valideres.
    [Theory]
    [InlineData("DNK")] // WB11-S2
    [InlineData("D1")]  // WB11-S3
    public async Task SearchCitiesAsync_WhenCountryCodeIsInvalid_ShouldThrowValidationException(string countryCode)
    {
        // Arrange
        SearchExternalCitiesRequest request = new SearchExternalCitiesRequest
        {
            CountryCode = countryCode
        };

        // Act
        Func<Task> act = () => _handler.SearchCitiesAsync(request);

        // Assert
        await act.Should().ThrowExactlyAsync<TravelAppValidationException>();
    }

    // Test case: ......... WB11-S4
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Dummy (Strict)
    // Why: ............... Bynavne med tal skal afvises, inden søgningen sendes til det eksterne API.
    [Fact]
    public async Task SearchCitiesAsync_WhenCityNameContainsDigit_ShouldThrowValidationException()
    {
        // Arrange
        SearchExternalCitiesRequest request = new SearchExternalCitiesRequest
        {
            CityName = "Berlin1",
            CountryCode = "DE"
        };

        // Act
        Func<Task> act = () => _handler.SearchCitiesAsync(request);

        // Assert
        await act.Should().ThrowExactlyAsync<TravelAppValidationException>();
    }

    // Test case: ......... WB11-S5
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Stub
    // Why: ............... Handleren skal returnere en tom liste frem for null, så manglende søgeresultater håndteres korrekt.
    [Fact]
    public async Task SearchCitiesAsync_WhenExternalClientReturnsNull_ShouldReturnEmptyList()
    {
        // Arrange
        string cityName = "Berlin";
        string countryCode = "DE";

        SearchExternalCitiesRequest request = new SearchExternalCitiesRequest
        {
            CityName = cityName,
            CountryCode = countryCode
        };

        _locationsStub.Setup(locations => locations.SearchCitiesAsync(cityName, countryCode)).ReturnsAsync((List<ExternalCityDTO>?)null);

        // Act
        List<ExternalCityDTO> actualCities = await _handler.SearchCitiesAsync(request);

        // Assert
        actualCities.Should().BeEmpty();
    }
}