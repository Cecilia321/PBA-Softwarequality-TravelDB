using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.ExternalLocations.GetExternalCityAndCountry;
using TravelApp.BusinessLogic.Handlers.Trips.CreateTrip;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.ExternalApiInterfaces;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.UnitTests.Whitebox.TripsTests.WB05;

/// <summary>
/// WB05-S1: Trip creation when the current user does not exist.
/// WB05-S2: Trip creation fails without saving when a destination does not exist.
/// WB10-S2: External city lookup returns no matching city.
/// </summary>
public class CreateTripHandlerTests
{
    private const int OwnerId = 15;

    private readonly Mock<IUserRepository> _usersStub;
    private readonly Mock<ITripRepository> _tripsMock;
    private readonly Mock<ICurrentUser> _currentUserStub;
    private readonly Mock<IExternalLocationsClient> _locationsStub;
    private readonly CreateTripHandler _handler;

    public CreateTripHandlerTests()
    {
        _usersStub = new Mock<IUserRepository>();
        _tripsMock = new Mock<ITripRepository>();
        _currentUserStub = new Mock<ICurrentUser>();
        _locationsStub = new Mock<IExternalLocationsClient>(MockBehavior.Strict);

        DateTimeOffset fixedTime = new DateTimeOffset(2026, 12, 3, 0, 0, 0, TimeSpan.Zero);
        FakeTimeProvider clock = new FakeTimeProvider(fixedTime);

        GetExternalCityAndCountryHandler citiesHandler = new GetExternalCityAndCountryHandler(_locationsStub.Object);

        _currentUserStub.Setup(user => user.UserId).Returns(OwnerId);

        _handler = new CreateTripHandler(_usersStub.Object, _tripsMock.Object, _currentUserStub.Object, citiesHandler, clock);
    }

    // Test case: ......... WB05-S1
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Stubs, Dummy, Fake
    // Why: ............... En rejse må ikke oprettes for en bruger, der ikke længere eksisterer.
    [Fact]
    public async Task CreateTripAsync_WhenCurrentUserDoesNotExist_ShouldThrowNotFoundException()
    {
        // Arrange
        List<int> externalCityIds = new List<int>();

        CreateTripRequest request = new CreateTripRequest
        {
            Status = TripStatus.Planned,
            ExternalCityIds = externalCityIds
        };

        _usersStub.Setup(users => users.UserExistsAsync(OwnerId)).ReturnsAsync(false);

        // Act
        Func<Task> act = () => _handler.CreateTripAsync(request);

        // Assert
        await act.Should().ThrowExactlyAsync<TravelAppNotFoundException>();
    }

    // Test case: ......... WB05-S2, WB10-S2
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Stubs, Dummy, Fake
    // Why: ............... Oprettelsen skal afbrydes, hvis en destination ikke findes i det eksterne API.
    [Fact]
    public async Task CreateTripAsync_WhenDestinationDoesNotExist_ShouldThrowNotFoundException()
    {
        // Arrange
        int externalCityId = 101;

        List<int> externalCityIds = new List<int>
        {
            externalCityId
        };

        CreateTripRequest request = new CreateTripRequest
        {
            Status = TripStatus.Planned,
            ExternalCityIds = externalCityIds
        };

        _usersStub.Setup(users => users.UserExistsAsync(OwnerId)).ReturnsAsync(true);
        _locationsStub.Setup(locations => locations.GetCityByIdAsync(externalCityId)).ReturnsAsync((ExternalCityDTO?)null);

        // Act
        Func<Task> act = () => _handler.CreateTripAsync(request);

        // Assert
        await act.Should().ThrowExactlyAsync<TravelAppNotFoundException>();
    }

    // Test case: ......... WB05-S2
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. Classical med interaction-based verification
    // Verification: ...... Interaction-based
    // Test Doubles: ...... Stubs, Mock, Fake
    // Why: ............... Repository må ikke blive bedt om at gemme rejsen, hvis en destination ikke findes.
    [Fact]
    public async Task CreateTripAsync_WhenDestinationDoesNotExist_ShouldNotSaveTrip()
    {
        // Arrange
        int externalCityId = 101;

        List<int> externalCityIds = new List<int>
        {
            externalCityId
        };

        CreateTripRequest request = new CreateTripRequest
        {
            Status = TripStatus.Planned,
            ExternalCityIds = externalCityIds
        };

        _usersStub.Setup(users => users.UserExistsAsync(OwnerId)).ReturnsAsync(true);
        _locationsStub.Setup(locations => locations.GetCityByIdAsync(externalCityId)).ReturnsAsync((ExternalCityDTO?)null);

        // Act
        // Record.ExceptionAsync() er en xUnit-metode, der opsamler exceptions,
        // så testen kan fortsætte til Assert uden brug af try/catch.
        await Record.ExceptionAsync(() => _handler.CreateTripAsync(request));

        // Assert
        _tripsMock.Verify(trips => trips.CreateTripForUserAndAddCitiesInATranscationAsync(It.IsAny<CreateTripDTO>(), It.IsAny<int>(), It.IsAny<IReadOnlyList<ImportedCityDTO>>()), Times.Never());
    }
}