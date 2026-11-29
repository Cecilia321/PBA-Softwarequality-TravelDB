using FluentAssertions;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Handlers.Trips.TripCity;
using TravelApp.BusinessLogic.Handlers.Trips.UpdateTrip;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.UnitTests.Blackbox.TripsTests;

public class UpdateTripHandlerTests
{
    private const int TripId = 101;
    private const int OwnerId = 15;

    private readonly Mock<ITripRepository> _trips = new();
    private readonly Mock<ICurrentUser> _currentUser = new();
    private readonly UpdateTripHandler _handler;

    public UpdateTripHandlerTests()
    {
        _currentUser.Setup(user => user.UserId).Returns(OwnerId);
        _trips.Setup(repo => repo.GetTripOwnerIdAsync(TripId)).ReturnsAsync((int?)OwnerId);

        _handler = new UpdateTripHandler(_trips.Object, _currentUser.Object);
    }

    // P19-T01: Ejeren ændrer noterne på en planlagt rejse.
    // Handleren skal sende de nye noter og rejsens datoer til repositoryet.
    [Fact]
    public async Task UpdateTripAsync_WhenOwnerChangesValidDetails_ShouldPassUpdateToRepository()
    {
        // Arrange
        DateTime startDate = DateTime.UtcNow.Date.AddDays(10);
        DateTime endDate = startDate.AddDays(1);

        _trips.Setup(repo => repo.GetDetailsAsync(TripId)).ReturnsAsync(new TripDetailsDTO
            {
                Id = TripId,
                Status = TripStatus.Planned,
                StartDate = startDate,
                EndDate = endDate,
                PlanNotes = "Besøg Tivoli"
            });

        var request = new UpdateTripRequest
        {
            Status = TripStatus.Planned,
            StartDate = startDate,
            EndDate = endDate,
            PlanNotes = "Besøg Nationalmuseet"
        };

        var updates = new List<UpdateTripDTO>();
        _trips.Setup(repo => repo.UpdateAsync(TripId, It.IsAny<UpdateTripDTO>())).Callback<int, UpdateTripDTO>((_, update) => updates.Add(update)).Returns(Task.CompletedTask);

        var expected = new UpdateTripDTO
        {
            Status = TripStatus.Planned,
            IsCompleted = false,
            StartDate = startDate,
            EndDate = endDate,
            PlanNotes = "Besøg Nationalmuseet"
        };

        // Act
        await _handler.UpdateTripAsync(TripId, request);

        // Assert
        updates.Should().BeEquivalentTo(new[] { expected });
    }

    // P19-T02: Ejeren beder om at fjerne en destination fra sin rejse.
    // Handleren skal sende det rigtige rejse-ID og by-ID til repositoryet.
    [Fact]
    public async Task RemoveCityAsync_WhenOwnerRequestsRemoval_ShouldPassTripAndCityToRepository()
    {
        // Arrange
        const int cityId = 42;
        var locations = new Mock<IExternalLocationsClient>();
        var removals = new List<(int TripId, int CityId)>();

        _trips.Setup(repo => repo.RemoveCityFromTripAsync(TripId, cityId)).Callback<int, int>((trip, city) => removals.Add((trip, city))).Returns(Task.CompletedTask);

        var tripCityHandler = new TripCityHandler(_trips.Object, _currentUser.Object, new GetExternalCityAndCountryHandler(locations.Object));

        // Act
        await tripCityHandler.RemoveCityAsync(TripId, cityId);

        // Assert
        removals.Should().Equal((TripId, cityId));
    }

    // P19-T03: Ejeren sætter slutdatoen til samme dato som den gemte startdato.
    // Handleren skal afvise ændringen, fordi slutdatoen skal ligge mindst én dag senere.
    [Fact]
    public async Task UpdateTripAsync_WhenEndDateEqualsStartDate_ShouldRejectUpdate()
    {
        // Arrange
        DateTime startDate = DateTime.UtcNow.Date.AddDays(10);
        _trips.Setup(repo => repo.GetDetailsAsync(TripId)).ReturnsAsync(new TripDetailsDTO { Id = TripId, StartDate = startDate });

        var request = new UpdateTripRequest
        {
            Status = TripStatus.Planned,
            EndDate = startDate
        };

        // Act
        Func<Task> act = () => _handler.UpdateTripAsync(TripId, request);

        // Assert
        await act.Should().ThrowAsync<TravelAppValidationException>();
    }

    // P19-T04: Ejeren forsøger at flytte startdatoen til i går.
    // Handleren skal afvise den nye startdato.
    [Fact]
    public async Task UpdateTripAsync_WhenNewStartDateIsInThePast_ShouldRejectUpdate()
    {
        // Arrange
        var request = new UpdateTripRequest
        {
            Status = TripStatus.Planned,
            StartDate = DateTime.UtcNow.Date.AddDays(-1)
        };

        // Act
        Func<Task> act = () => _handler.UpdateTripAsync(TripId, request);

        // Assert
        await act.Should().ThrowAsync<TravelAppValidationException>();
    }

    // P19-T05: Brugeren forsøger at redigere en rejse med et ukendt ID.
    // Handleren skal melde, at rejsen ikke blev fundet.
    [Fact]
    public async Task UpdateTripAsync_WhenTripDoesNotExist_ShouldThrowNotFound()
    {
        // Arrange
        const int unknownTripId = 999;
        _trips.Setup(repo => repo.GetTripOwnerIdAsync(unknownTripId)).ReturnsAsync((int?)null);

        var request = new UpdateTripRequest { Status = TripStatus.Planned };

        // Act
        Func<Task> act = () => _handler.UpdateTripAsync(unknownTripId, request);

        // Assert
        await act.Should().ThrowAsync<TravelAppNotFoundException>();
    }

    // P19-T06: En almindelig bruger forsøger at redigere en andens rejse.
    // Handleren skal afvise adgangen.
    [Fact]
    public async Task UpdateTripAsync_WhenUserIsNeitherOwnerNorAdmin_ShouldThrowForbidden()
    {
        // Arrange
        _currentUser.Setup(user => user.UserId).Returns(OwnerId + 1);
        _currentUser.Setup(user => user.IsAdmin).Returns(false);
        var request = new UpdateTripRequest { Status = TripStatus.Planned };

        // Act
        Func<Task> act = () => _handler.UpdateTripAsync(TripId, request);

        // Assert
        await act.Should().ThrowAsync<TravelAppForbiddenException>();
    }
}