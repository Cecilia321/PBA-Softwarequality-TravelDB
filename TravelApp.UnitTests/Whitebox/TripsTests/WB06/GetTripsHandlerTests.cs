using FluentAssertions;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Pagination;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Handlers.Trips.GetTrip;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.UnitTests.Whitebox.TripsTests.WB06;

/// <summary>
/// WB06-S1: Invalid page number.
/// WB06-S2: Repository result containing trips with different owners.
/// </summary>
public class GetTripsHandlerTests
{
    private readonly Mock<ITripRepository> _tripsStub;
    private readonly Mock<ICurrentUser> _currentUserStub;
    private readonly GetTripsHandler _handler;

    public GetTripsHandlerTests()
    {
        _tripsStub = new Mock<ITripRepository>();
        _currentUserStub = new Mock<ICurrentUser>();

        _handler = new GetTripsHandler(_tripsStub.Object, _currentUserStub.Object);
    }

    // Test case: ......... WB06-S1
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Dummies
    // Why: ............... Et ugyldigt sidetal skal afvises, inden handleren henter rejser fra repository.
    [Fact]
    public async Task GetTripsAsync_WhenPageNumberIsBelowOne_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        int invalidPageNumber = 0;

        // Act
        Func<Task> act = () => _handler.GetTripsAsync(pageNumber: invalidPageNumber);

        // Assert
        await act.Should().ThrowExactlyAsync<ArgumentOutOfRangeException>();
    }

    // Test case: ......... WB06-S2
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Stubs
    // Why: ............... Handleren må ikke returnere andre brugeres rejser, selvom repository returnerer et blandet resultat.
    [Fact]
    public async Task GetTripsAsync_WhenRepositoryReturnsTripsWithDifferentOwners_ShouldReturnOnlyOwnedTrips()
    {
        // Arrange
        int currentUserId = 10;
        int otherUserId = 20;

        int ownedTripId = 101;
        int otherTripId = 102;

        int pageNumber = 1;
        int pageSize = 10;

        DateTime startDate = new DateTime(2027, 7, 1, 0, 0, 0, DateTimeKind.Unspecified);
        DateTime endDate = new DateTime(2027, 7, 6, 0, 0, 0, DateTimeKind.Unspecified);

        TripSummaryDTO ownedTrip = new TripSummaryDTO
        {
            Id = ownedTripId,
            UserId = currentUserId,
            StartDate = startDate,
            EndDate = endDate,
            Status = TripStatus.Planned
        };

        TripSummaryDTO otherTrip = new TripSummaryDTO
        {
            Id = otherTripId,
            UserId = otherUserId,
            StartDate = startDate,
            EndDate = endDate,
            Status = TripStatus.Planned
        };

        List<TripSummaryDTO> tripSummaries = new List<TripSummaryDTO>
        {
            otherTrip,
            ownedTrip
        };

        PagedResultDTO<TripSummaryDTO> repositoryResult = new PagedResultDTO<TripSummaryDTO>
        {
            Items = tripSummaries,
            TotalCount = 2,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        _currentUserStub.Setup(user => user.UserId).Returns(currentUserId);
        _currentUserStub.Setup(user => user.IsAdmin).Returns(false);
        _tripsStub.Setup(repository => repository.GetSummariesByUserAsync(currentUserId, countryId: null, continentId: null, pageNumber, pageSize)).ReturnsAsync(repositoryResult);

        // Act
        PagedResultDTO<GetTripsResponse> actualOverview = await _handler.GetTripsAsync(pageNumber: pageNumber);

        // Assert
        actualOverview.Items.Select(trip => trip.Id).Should().Equal(ownedTripId);
    }
}