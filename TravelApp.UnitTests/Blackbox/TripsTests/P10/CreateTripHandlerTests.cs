using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Handlers.ExternalLocations.GetExternalCityAndCountry;
using TravelApp.BusinessLogic.Handlers.Trips.CreateTrip;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.ExternalApiInterfaces;
using TravelApp.BusinessLogic.Models;



namespace TravelApp.UnitTests.Blackbox.TripsTests.P10;

// P10 - Missing destinations (null).
// Rest of P10 is covered in TripRulesTests
// Black-box Testing - Equivalence Partitioning.
// Classical Approach (Sociable Unit Test).
// External dependencies are stubbed, and FakeTimeProvider replaces the clock.

/// <summary>
/// P10 - Missing destinations (null).
/// Remaining P10 test cases are covered in TripRulesTests.
/// </summary>
public class CreateTripHandlerTests
{
    // Hardcoded test values
    private const int OwnerId = 15;
    private const int CreatedTripId = 101;

    // Test doubles replace external dependencies
    private readonly Mock<IUserRepository> _usersStub = new();
    private readonly Mock<ITripRepository> _tripsStub = new();
    private readonly Mock<ICurrentUser> _currentUserStub = new();
    private readonly Mock<IExternalLocationsClient> _locationsStub = new();

    private readonly CreateTripHandler _handler;

    // Common setup - executed before each test
    public CreateTripHandlerTests()
    {
        // Simulates an authenticated user
        _currentUserStub
            .Setup(user => user.UserId)
            .Returns(OwnerId);

        // Simulates that the user exists in the database
        _usersStub
            .Setup(users => users.UserExistsAsync(OwnerId))
            .ReturnsAsync(true);

        // Simulates creating a trip in the database.
        // Returns the expected trip ID when the destination list is empty.
        _tripsStub
            .Setup(trips => trips.CreateTripForUserAndAddCitiesInATranscationAsync(
                It.IsAny<CreateTripDTO>(),
                OwnerId,
                It.Is<IReadOnlyList<ImportedCityDTO>>(cities => cities.Count == 0)))
            .ReturnsAsync(CreatedTripId);

        // Uses the real handler without connecting to the external API
        GetExternalCityAndCountryHandler cities =
            new GetExternalCityAndCountryHandler(_locationsStub.Object);

        // System Under Test (SUT).
        // Dependencies are injected, and the system clock is replaced.
        _handler = new CreateTripHandler(
            _usersStub.Object,
            _tripsStub.Object,
            _currentUserStub.Object,
            cities,
            new FakeTimeProvider());
    }

    // P10 - Positive: missing destinations
    [Fact]
    public async Task CreateTripAsync_WhenDestinationsAreNull_ShouldCreateTrip()
    {
        // Arrange
        // Create a valid request with a missing destination list
        CreateTripRequest request = new CreateTripRequest
        {
            Status = TripStatus.Planned,
            ExternalCityIds = null!
        };

        // Act
        CreateTripDTO trip = await _handler.CreateTripAsync(request);

        // Assert
        // Verify that the trip was successfully created with the expected ID
        trip.Id.Should().Be(CreatedTripId);
    }
}