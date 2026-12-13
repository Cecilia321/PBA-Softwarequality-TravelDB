using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Handlers.Trips.CreateTrip;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.UnitTests.Whitebox.TripsTests.WB04;

public class CreateTripHandlerTests
{
    // Hardcoded test values
    private const int OwnerId = 15;

    // Test doubles replace external dependencies
    private readonly Mock<IUserRepository> _usersStub = new();
    private readonly Mock<ITripRepository> _tripsStub = new();
    private readonly Mock<ICurrentUser> _currentUserStub = new();
    private readonly Mock<IExternalLocationsClient> _locationsStub = new();

    private readonly CreateTripHandler _handler;

    // Common setup - executed before each test
    public CreateTripHandlerTests()
    {
        // Fixed date makes the tests independent of the system clock
        FakeTimeProvider clock = new(
            new DateTimeOffset(2026, 12, 3, 0, 0, 0, TimeSpan.Zero));

        // Simulates an authenticated user
        _currentUserStub
            .Setup(user => user.UserId)
            .Returns(OwnerId);

        // Simulates that the user exists in the database
        _usersStub
            .Setup(users => users.UserExistsAsync(OwnerId))
            .ReturnsAsync(true);

        // Uses the real handler without connecting to the external API
        GetExternalCityAndCountryHandler cities =
            new GetExternalCityAndCountryHandler(_locationsStub.Object);

        // System Under Test (SUT)
        _handler = new CreateTripHandler(
            _usersStub.Object,
            _tripsStub.Object,
            _currentUserStub.Object,
            cities,
            clock);
    }

    // WB05-S1 - Current user does not exist
    // Classical approach: verifies observable behaviour.
    [Fact]
    public async Task CreateTripAsync_WhenCurrentUserDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        CreateTripRequest request = new()
        {
            Status = TripStatus.Planned,
            ExternalCityIds = new List<int>()
        };

        // Simulates that the current user does not exist in the database
        _usersStub
            .Setup(users => users.UserExistsAsync(OwnerId))
            .ReturnsAsync(false);

        // Act
        Func<Task> act = () => _handler.CreateTripAsync(request);

        // Assert
        await act.Should().ThrowExactlyAsync<TravelAppNotFoundException>();
    }

    // WB05-S2 - Destination does not exist
    // Closer to London approach, verifies interaction with a mocked dependency.
    [Fact]
    public async Task CreateTripAsync_WhenDestinationDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        const int externalCityId = 101;

        CreateTripRequest request = new()
        {
            Status = TripStatus.Planned,
            ExternalCityIds = new List<int> { externalCityId }
        };

        // Simulates that the destination does not exist in the external API
        _locationsStub
            .Setup(locations => locations.GetCityByIdAsync(externalCityId))
            .ReturnsAsync((ExternalCityDTO?)null);

        // Act
        Func<Task> act = () => _handler.CreateTripAsync(request);

        // Assert
        await act.Should().ThrowExactlyAsync<TravelAppNotFoundException>();
    }
}