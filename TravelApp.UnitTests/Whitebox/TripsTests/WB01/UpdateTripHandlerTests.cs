using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Trips.UpdateTrip;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.UnitTests.Whitebox.TripsTests.WB01;

/// <summary>
/// WB01-S1: Updating only the trip status.
/// WB01-S2: Updating only the trip end date.
/// WB01-S3: Updating only the trip planning notes.
/// WB01-S4: Trip disappears between repository lookups.
/// </summary>
public class UpdateTripHandlerTests
{
    private const int TripId = 101;
    private const int OwnerId = 15;

    private readonly Mock<ITripRepository> _tripsMock;
    private readonly Mock<ICurrentUser> _currentUserStub;
    private readonly FakeTimeProvider _clock;
    private readonly UpdateTripHandler _handler;

    public UpdateTripHandlerTests()
    {
        _tripsMock = new Mock<ITripRepository>();
        _currentUserStub = new Mock<ICurrentUser>();

        DateTimeOffset fixedTime = new DateTimeOffset(2026, 12, 3, 0, 0, 0, TimeSpan.Zero);
        _clock = new FakeTimeProvider(fixedTime);

        _currentUserStub.Setup(user => user.UserId).Returns(OwnerId);
        _currentUserStub.Setup(user => user.IsAdmin).Returns(false);
        _tripsMock.Setup(trips => trips.GetTripOwnerIdAsync(TripId)).ReturnsAsync(OwnerId);

        _handler = new UpdateTripHandler(_tripsMock.Object, _currentUserStub.Object, _clock);
    }

    // Test case: ......... WB01-S1
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. London-inspireret
    // Verification: ...... Interaction-based
    // Test Doubles: ...... Mock, Stub, Fake
    // Why: ............... Kun status må sendes som en ændring til repository, når brugeren udelukkende ændrer status.
    [Fact]
    public async Task UpdateTripAsync_WhenOnlyStatusChanges_ShouldUpdateOnlyStatus()
    {
        // Arrange
        UpdateTripRequest request = new UpdateTripRequest
        {
            Status = TripStatus.Completed
        };

        UpdateTripDTO expectedUpdate = new UpdateTripDTO
        {
            Status = request.Status
        };

        UpdateTripDTO? actualUpdate = null;

        _tripsMock.Setup(trips => trips.UpdateAsync(TripId, It.IsAny<UpdateTripDTO>()))
            .Callback<int, UpdateTripDTO>((updatedTripId, update) =>
            {
                actualUpdate = update;
            })
            .Returns(Task.CompletedTask);

        // Act
        await _handler.UpdateTripAsync(TripId, request);

        // Assert
        actualUpdate.Should().BeEquivalentTo(expectedUpdate);
    }

    // Test case: ......... WB01-S2
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. London-inspireret
    // Verification: ...... Interaction-based
    // Test Doubles: ...... Mock, Stub, Fake
    // Why: ............... En gyldig ændring af slutdatoen skal accepteres, uden at øvrige felter sendes som ændringer til repository.
    [Fact]
    public async Task UpdateTripAsync_WhenOnlyEndDateChanges_ShouldUpdateOnlyEndDate()
    {
        // Arrange
        DateTime startDate = _clock.GetUtcNow().UtcDateTime.AddDays(10);
        DateTime originalEndDate = startDate.AddDays(3);
        DateTime updatedEndDate = startDate.AddDays(5);

        TripDetailsDTO existingTrip = new TripDetailsDTO
        {
            StartDate = startDate,
            EndDate = originalEndDate
        };

        _tripsMock.Setup(trips => trips.GetDetailsAsync(TripId)).ReturnsAsync(existingTrip);

        UpdateTripRequest request = new UpdateTripRequest
        {
            EndDate = updatedEndDate
        };

        UpdateTripDTO expectedUpdate = new UpdateTripDTO
        {
            EndDate = updatedEndDate
        };

        UpdateTripDTO? actualUpdate = null;

        _tripsMock.Setup(trips => trips.UpdateAsync(TripId, It.IsAny<UpdateTripDTO>()))
            .Callback<int, UpdateTripDTO>((updatedTripId, update) =>
            {
                actualUpdate = update;
            })
            .Returns(Task.CompletedTask);

        // Act
        await _handler.UpdateTripAsync(TripId, request);

        // Assert
        actualUpdate.Should().BeEquivalentTo(expectedUpdate);
    }

    // Test case: ......... WB01-S3
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. London-inspireret
    // Verification: ...... Interaction-based
    // Test Doubles: ...... Mock, Stub, Fake
    // Why: ............... Når brugeren kun ændrer planlægningsnoten, må øvrige felter ikke sendes som ændringer til repository.
    [Fact]
    public async Task UpdateTripAsync_WhenOnlyPlanNotesChanges_ShouldUpdateOnlyPlanNotes()
    {
        // Arrange
        DateTime startDate = _clock.GetUtcNow().UtcDateTime.AddDays(10);

        TripDetailsDTO existingTrip = new TripDetailsDTO
        {
            StartDate = startDate
        };

        _tripsMock.Setup(trips => trips.GetDetailsAsync(TripId)).ReturnsAsync(existingTrip);

        UpdateTripRequest request = new UpdateTripRequest
        {
            PlanNotes = "Updated notes"
        };

        UpdateTripDTO expectedUpdate = new UpdateTripDTO
        {
            PlanNotes = request.PlanNotes
        };

        UpdateTripDTO? actualUpdate = null;

        _tripsMock.Setup(trips => trips.UpdateAsync(TripId, It.IsAny<UpdateTripDTO>()))
            .Callback<int, UpdateTripDTO>((updatedTripId, update) =>
            {
                actualUpdate = update;
            })
            .Returns(Task.CompletedTask);

        // Act
        await _handler.UpdateTripAsync(TripId, request);

        // Assert
        actualUpdate.Should().BeEquivalentTo(expectedUpdate);
    }

    // Test case: ......... WB01-S4
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Stubs, Fake
    // Why: ............... Ændringen skal afvises, hvis rejsen ikke længere eksisterer, når dens detaljer hentes.
    [Fact]
    public async Task UpdateTripAsync_WhenTripDisappearsBetweenLookups_ShouldThrowNotFoundException()
    {
        // Arrange
        UpdateTripRequest request = new UpdateTripRequest
        {
            PlanNotes = "Updated notes"
        };

        _tripsMock.Setup(trips => trips.GetDetailsAsync(TripId)).ReturnsAsync((TripDetailsDTO?)null);

        // Act
        Func<Task> act = () => _handler.UpdateTripAsync(TripId, request);

        // Assert
        await act.Should().ThrowExactlyAsync<TravelAppNotFoundException>();
    }
}