using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Trips.UpdateTrip;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.UnitTests.Whitebox.TripsTests.WB01
{
    public class UpdateTripHandlerTests
    {
        // Hardcoded test values
        private const int TripId = 101;
        private const int OwnerId = 15;
        private static readonly DateTime StartDate = new(2026, 12, 13);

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
                .ReturnsAsync(OwnerId);

            // Simulates the existing trip details
            _tripsStub
                .Setup(trips => trips.GetDetailsAsync(TripId))
                .ReturnsAsync(new TripDetailsDTO
                {
                    StartDate = StartDate,
                    EndDate = StartDate.AddDays(3)
                });

            // System Under Test (SUT)
            _handler = new UpdateTripHandler(
                _tripsStub.Object,
                _currentUserStub.Object,
                clock);
        }

        // WB01-S1 - Only status is updated
        // Closer to London approach, verifies interaction with a mocked dependency.
        [Fact]
        public async Task UpdateTripAsync_WhenOnlyStatusChanges_UpdatesOnlyStatus()
        {
            // Arrange
            UpdateTripRequest request = new()
            {
                Status = TripStatus.Completed
            };

            UpdateTripDTO expected = new()
            {
                Status = request.Status
            };

            UpdateTripDTO? actual = null;

            _tripsStub
                .Setup(trips => trips.UpdateAsync(TripId, It.IsAny<UpdateTripDTO>()))
                .Callback<int, UpdateTripDTO>((_, update) => actual = update)
                .Returns(Task.CompletedTask);

            // Act
            await _handler.UpdateTripAsync(TripId, request);

            // Assert
            actual.Should().BeEquivalentTo(expected);
        }

        // WB01-S2 - Only EndDate is updated
        // Closer to London approach, verifies interaction with a mocked dependency.
        [Fact]
        public async Task UpdateTripAsync_WhenOnlyEndDateChanges_UpdatesOnlyEndDate()
        {
            // Arrange
            UpdateTripRequest request = new()
            {
                EndDate = StartDate.AddDays(5)
            };

            UpdateTripDTO expected = new()
            {
                EndDate = request.EndDate
            };

            UpdateTripDTO? actual = null;

            _tripsStub
                .Setup(trips => trips.UpdateAsync(TripId, It.IsAny<UpdateTripDTO>()))
                .Callback<int, UpdateTripDTO>((_, update) => actual = update)
                .Returns(Task.CompletedTask);

            // Act
            await _handler.UpdateTripAsync(TripId, request);

            // Assert
            actual.Should().BeEquivalentTo(expected);
        }

        // WB01-S3 - Only PlanNotes is updated
        // Closer to London approach, verifies interaction with a mocked dependency.
        [Fact]
        public async Task UpdateTripAsync_WhenOnlyPlanNotesChanges_UpdatesOnlyPlanNotes()
        {
            // Arrange
            UpdateTripRequest request = new()
            {
                PlanNotes = "Updated notes"
            };

            UpdateTripDTO expected = new()
            {
                PlanNotes = request.PlanNotes
            };

            UpdateTripDTO? actual = null;

            _tripsStub
                .Setup(trips => trips.UpdateAsync(TripId, It.IsAny<UpdateTripDTO>()))
                .Callback<int, UpdateTripDTO>((_, update) => actual = update)
                .Returns(Task.CompletedTask);

            // Act
            await _handler.UpdateTripAsync(TripId, request);

            // Assert
            actual.Should().BeEquivalentTo(expected);
        }

        // WB01-S4 - Trip disappears between lookups, throws exception
        // Classical approach, verifies observable behaviour.
        [Fact]
        public async Task UpdateTripAsync_WhenTripDisappearsBetweenLookups_ThrowsNotFoundException()
        {
            // Arrange
            UpdateTripRequest request = new()
            {
                PlanNotes = "Updated notes"
            };

            _tripsStub
                .Setup(trips => trips.GetDetailsAsync(TripId))
                .ReturnsAsync((TripDetailsDTO?)null);

            // Act
            Func<Task> act = () => _handler.UpdateTripAsync(TripId, request);

            // Assert
            await act.Should().ThrowExactlyAsync<TravelAppNotFoundException>();
        }
    }
}
