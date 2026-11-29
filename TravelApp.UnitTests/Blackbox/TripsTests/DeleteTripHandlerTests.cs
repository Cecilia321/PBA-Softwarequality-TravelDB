using FluentAssertions;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Trips.DeleteTrip;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.UnitTests.Blackbox.TripsTests;

public class DeleteTripHandlerTests
{
    private const int TripId = 101;
    private const int OwnerId = 15;

    private readonly Mock<ITripRepository> _trips = new();
    private readonly Mock<ICurrentUser> _currentUser = new();
    private readonly DeleteTripHandler _handler;

    public DeleteTripHandlerTests()
    {
        _currentUser.Setup(user => user.UserId).Returns(OwnerId);
        _handler = new DeleteTripHandler(_trips.Object, _currentUser.Object);
    }

    // P20-T01: Ejeren beder om at slette sin egen rejse.
    // Handleren skal bede repositoryet om at slette den rigtige rejse én gang.
    [Fact]
    public async Task DeleteTripAsync_WhenUserOwnsTrip_ShouldPassTripIdToRepository()
    {
        // Arrange
        var deletedIds = new List<int>();
        _trips.Setup(repo => repo.GetTripOwnerIdAsync(TripId)).ReturnsAsync((int?)OwnerId);
        _trips.Setup(repo => repo.DeleteAsync(TripId)).Callback<int>(id => deletedIds.Add(id)).Returns(Task.CompletedTask);

        // Act
        await _handler.DeleteTripAsync(TripId);

        // Assert
        deletedIds.Should().Equal(TripId);
    }

    // P20-T02: En almindelig bruger forsøger at slette en andens rejse.
    // Handleren skal afvise adgangen.
    [Fact]
    public async Task DeleteTripAsync_WhenUserIsNeitherOwnerNorAdmin_ShouldThrowForbidden()
    {
        // Arrange
        _currentUser.Setup(user => user.IsAdmin).Returns(false);
        _trips.Setup(repo => repo.GetTripOwnerIdAsync(TripId)).ReturnsAsync((int?)(OwnerId + 1));

        // Act
        Func<Task> act = () => _handler.DeleteTripAsync(TripId);

        // Assert
        await act.Should().ThrowAsync<TravelAppForbiddenException>();
    }

    // P20-T03: Repositoryet finder ingen rejse med det angivne ID.
    // Handleren skal melde, at rejsen ikke blev fundet.
    [Fact]
    public async Task DeleteTripAsync_WhenTripDoesNotExist_ShouldThrowNotFound()
    {
        // Arrange
        _trips.Setup(repo => repo.GetTripOwnerIdAsync(TripId)).ReturnsAsync((int?)null);

        // Act
        Func<Task> act = () => _handler.DeleteTripAsync(TripId);

        // Assert
        await act.Should().ThrowAsync<TravelAppNotFoundException>();
    }
}