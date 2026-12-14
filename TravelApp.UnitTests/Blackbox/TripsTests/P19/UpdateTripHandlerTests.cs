using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Trips.UpdateTrip;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;

// P19-T03, P19-T04, P19-T05 and P19-T06.
// Black-box Testing - Equivalence Partitioning.
// Classical Approach.
// Repository and current user are stubbed.
// FakeTimeProvider replaces the system clock.
namespace TravelApp.UnitTests.Blackbox.TripsTests.P19;

/// <summary>
/// P19-T03
/// P19-T04
/// P19-T05
/// P19-T06
/// </summary>
public class UpdateTripHandlerTests
{
    // Hardcoded test values
    private const int TripId = 101;
    private const int OwnerId = 15;
    private const int OtherUserId = 16;
    private const int UnknownTripId = 999;

    private static readonly DateTime StartDate = new(2026, 12, 13);
    private static readonly DateTime PastStartDate = new(2026, 12, 2);

    // Test doubles
    private readonly Mock<ITripRepository> _tripsStub = new();
    private readonly Mock<ICurrentUser> _currentUserStub = new();

    private readonly UpdateTripHandler _handler;

    // Common setup - executed before each test
    public UpdateTripHandlerTests()
    {
        // Fixed date makes the tests independent of the system clock
        FakeTimeProvider clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 3, 0, 0, 0, TimeSpan.Zero));

        // Simulates an authenticated user without admin rights
        _currentUserStub
            .Setup(user => user.UserId)
            .Returns(OwnerId);

        _currentUserStub
            .Setup(user => user.IsAdmin)
            .Returns(false);

        // Simulates an existing trip owned by the current user
        _tripsStub
            .Setup(trips => trips.GetTripOwnerIdAsync(TripId))
            .ReturnsAsync((int?)OwnerId);

        // System Under Test (SUT)
        _handler = new UpdateTripHandler(
            _tripsStub.Object,
            _currentUserStub.Object,
            clock);
    }

    // Test case: P19-T03
    // Test level: Unit Test
    // Why: Classical Approach. Vi bruger en stub til at levere rejsens startdato og verificerer, at en ugyldig slutdato afvises.
    [Fact]
    public async Task UpdateTripAsync_WhenEndDateEqualsStartDate_ShouldRejectUpdate()
    {
        // Arrange
        TripDetailsDTO existingTrip = new TripDetailsDTO
        {
            Id = TripId,
            StartDate = StartDate
        };

        // Stub returns the existing trip from the database
        _tripsStub
            .Setup(trips => trips.GetDetailsAsync(TripId))
            .ReturnsAsync(existingTrip);

        UpdateTripRequest request = new UpdateTripRequest
        {
            Status = TripStatus.Planned,
            EndDate = StartDate
        };

        // Act
        Func<Task> act = () => _handler.UpdateTripAsync(TripId, request);

        // Assert
        await act.Should().ThrowAsync<TravelAppValidationException>();
    }

    // Test case: P19-T04
    // Test level: Unit Test
    // Why: Vi bruger FakeTimeProvider for at sikre, at en startdato i fortiden afvises.
    [Fact]
    public async Task UpdateTripAsync_WhenNewStartDateIsInThePast_ShouldRejectUpdate()
    {
        // Arrange
        UpdateTripRequest request = new UpdateTripRequest
        {
            Status = TripStatus.Planned,
            StartDate = PastStartDate
        };

        // Act
        Func<Task> act = () => _handler.UpdateTripAsync(TripId, request);

        // Assert
        await act.Should().ThrowAsync<TravelAppValidationException>();
    }

    // Test case: P19-T05
    // Test level: Unit Test
    // Why: Vi bruger en stub til at simulere en ukendt rejse og verificerer den forventede exception.
    [Fact]
    public async Task UpdateTripAsync_WhenTripDoesNotExist_ShouldThrowNotFound()
    {
        // Arrange
        // Simulates a trip that does not exist in the database
        _tripsStub
            .Setup(trips => trips.GetTripOwnerIdAsync(UnknownTripId))
            .ReturnsAsync((int?)null);

        UpdateTripRequest request = new UpdateTripRequest
        {
            Status = TripStatus.Planned
        };

        // Act
        Func<Task> act = () => _handler.UpdateTripAsync(UnknownTripId, request);

        // Assert
        await act.Should().ThrowAsync<TravelAppNotFoundException>();
    }

    // Test case: P19-T06
    // Test level: Unit Test
    // Why: Vi bruger stubs til at simulere en anden ejer og verificerer, at opdateringen afvises.
    [Fact]
    public async Task UpdateTripAsync_WhenUserIsNeitherOwnerNorAdmin_ShouldThrowForbidden()
    {
        // Arrange
        // Changes the owner of the trip to another user
        _tripsStub
            .Setup(trips => trips.GetTripOwnerIdAsync(TripId))
            .ReturnsAsync((int?)OtherUserId);

        UpdateTripRequest request = new UpdateTripRequest
        {
            Status = TripStatus.Planned
        };

        // Act
        Func<Task> act = () => _handler.UpdateTripAsync(TripId, request);

        // Assert
        await act.Should().ThrowAsync<TravelAppForbiddenException>();
    }
}