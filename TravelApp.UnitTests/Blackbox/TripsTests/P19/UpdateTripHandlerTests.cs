using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Trips.UpdateTrip;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.UnitTests.Blackbox.TripsTests.P19;

/// <summary>
/// P19-T01 (Integration)
/// P19-T02 (Integration)
/// P19-T03
/// P19-T04
/// P19-T05
/// P19-T06
/// </summary>
public class UpdateTripHandlerTests
{
    private const int TripId = 101;
    private const int OwnerId = 15;

    private readonly Mock<ITripRepository> _trips = new();
    private readonly Mock<ICurrentUser> _currentUser = new();
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 3, 0, 0, 0, TimeSpan.Zero));

    // Test case: P19-T03
    // Test level: Unit Test
    // Why: Repositoryet giver handleren den gemte startdato, så vi kan
    // kontrollere, at en slutdato på samme dag bliver afvist.
    [Fact]
    public async Task UpdateTripAsync_WhenEndDateEqualsStartDate_ShouldRejectUpdate()
    {
        // Arrange
        DateTime startDate = new DateTime(2026, 12, 13);

        _currentUser.Setup(user => user.UserId).Returns(OwnerId);
        _trips.Setup(repository => repository.GetTripOwnerIdAsync(TripId)).ReturnsAsync((int?)OwnerId);
        _trips.Setup(repository => repository.GetDetailsAsync(TripId)).ReturnsAsync(new TripDetailsDTO
            {
                Id = TripId,
                StartDate = startDate,
                EndDate = startDate.AddDays(2),
                Status = TripStatus.Planned
            });

        UpdateTripHandler handler = new UpdateTripHandler(_trips.Object, _currentUser.Object, _clock);

        UpdateTripRequest request = new UpdateTripRequest
        {
            EndDate = startDate
        };

        // Act
        Func<Task> act = () => handler.UpdateTripAsync(TripId, request);

        // Assert
        await act.Should().ThrowAsync<TravelAppValidationException>();
    }

    // Test case: P19-T04
    // Test level: Unit Test
    // Why: FakeTimeProvider fastlåser dags dato, så vi kan kontrollere,
    // at handleren afviser en ny startdato i går.
    [Fact]
    public async Task UpdateTripAsync_WhenNewStartDateIsInThePast_ShouldRejectUpdate()
    {
        // Arrange
        UpdateTripHandler handler = new UpdateTripHandler(_trips.Object, _currentUser.Object, _clock);

        UpdateTripRequest request = new UpdateTripRequest
        {
            StartDate = _clock.GetUtcNow().UtcDateTime.Date.AddDays(-1)
        };

        // Act
        Func<Task> act = () => handler.UpdateTripAsync(TripId, request);

        // Assert
        await act.Should().ThrowAsync<TravelAppValidationException>();
    }

    // Test case: P19-T05
    // Test level: Unit Test
    // Why: Repositoryet returnerer ingen ejer for rejse-ID'et, så vi kan
    // kontrollere, at handleren melder rejsen som manglende.
    [Fact]
    public async Task UpdateTripAsync_WhenTripDoesNotExist_ShouldThrowNotFound()
    {
        // Arrange
        const int unknownTripId = 999;

        _currentUser.Setup(user => user.UserId).Returns(OwnerId);
        _trips.Setup(repository => repository.GetTripOwnerIdAsync(unknownTripId)).ReturnsAsync((int?)null);

        UpdateTripHandler handler = new UpdateTripHandler(_trips.Object, _currentUser.Object, _clock);

        UpdateTripRequest request = new UpdateTripRequest
        {
            Status = TripStatus.Planned
        };

        // Act
        Func<Task> act = () => handler.UpdateTripAsync(unknownTripId, request);

        // Assert
        await act.Should().ThrowAsync<TravelAppNotFoundException>();
    }

    // Test case: P19-T06
    // Test level: Unit Test
    // Why: Vi simulerer en almindelig bruger og en anden ejer for at
    // kontrollere, at handleren afviser redigeringen.
    [Fact]
    public async Task UpdateTripAsync_WhenUserIsNeitherOwnerNorAdmin_ShouldThrowForbidden()
    {
        // Arrange
        const int otherUserId = 16;

        _currentUser.Setup(user => user.UserId).Returns(otherUserId);
        _currentUser.Setup(user => user.IsAdmin).Returns(false);
        _trips.Setup(repository => repository.GetTripOwnerIdAsync(TripId)).ReturnsAsync((int?)OwnerId);

        UpdateTripHandler handler = new UpdateTripHandler(_trips.Object, _currentUser.Object, _clock);

        UpdateTripRequest request = new UpdateTripRequest
        {
            Status = TripStatus.Planned
        };

        // Act
        Func<Task> act = () => handler.UpdateTripAsync(TripId, request);

        // Assert
        await act.Should().ThrowAsync<TravelAppForbiddenException>();
    }
}