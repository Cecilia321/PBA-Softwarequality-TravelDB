using FluentAssertions;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Pagination;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Handlers.Trips.GetTrip;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.UnitTests.Blackbox.TripsTests;

/// <summary>Black-box tests for P13 (oversigt over egne rejser, FR-08).</summary>
public class GetTripsHandlerTests
{
    private const int CurrentUserId = 15;
    private const int PageNumber = 1;
    private const int PageSize = 10;

    private readonly Mock<ITripRepository> _trips = new Mock<ITripRepository>();
    private readonly GetTripsHandler _handler;

    public GetTripsHandlerTests()
    {
        Mock<ICurrentUser> currentUser = new Mock<ICurrentUser>();
        currentUser.Setup(user => user.UserId).Returns(CurrentUserId);

        _handler = new GetTripsHandler(_trips.Object, currentUser.Object);
    }

    // P13-T01: Ingen egne rejser og ingen andres rejser giver en tom oversigt.
    [Fact]
    public async Task GetTripsAsync_WhenNobodyHasTrips_ShouldReturnAnEmptyOverview()
    {
        // Arrange
        List<TripSummaryDTO> storedTrips = new List<TripSummaryDTO>();
        PagedResultDTO<TripSummaryDTO> storedPage = new PagedResultDTO<TripSummaryDTO>
        {
            Items = storedTrips,
            TotalCount = storedTrips.Count,
            PageNumber = PageNumber,
            PageSize = PageSize
        };

        _trips.Setup(repository => repository.GetSummariesByUserAsync(CurrentUserId, null, null, PageNumber, PageSize)).ReturnsAsync(storedPage);

        // Act
        PagedResultDTO<GetTripsResponse> actualOverview = await _handler.GetTripsAsync();

        // Assert
        actualOverview.Items.Should().BeEmpty();
    }

    // P13-T02: Én egen rejse skal med i oversigten.
    [Fact]
    public async Task GetTripsAsync_WhenTheUserHasOneTrip_ShouldReturnThatTrip()
    {
        // Arrange
        List<TripSummaryDTO> storedTrips = new List<TripSummaryDTO>();
        TripSummaryDTO trip = new TripSummaryDTO { Id = 1, UserId = CurrentUserId };
        storedTrips.Add(trip);

        PagedResultDTO<TripSummaryDTO> storedPage = new PagedResultDTO<TripSummaryDTO>();
        storedPage.Items = storedTrips;
        storedPage.TotalCount = storedTrips.Count;
        storedPage.PageNumber = PageNumber;
        storedPage.PageSize = PageSize;

        _trips.Setup(repository => repository.GetSummariesByUserAsync(CurrentUserId, null, null, PageNumber, PageSize)).ReturnsAsync(storedPage);

        // Act
        PagedResultDTO<GetTripsResponse> actualOverview = await _handler.GetTripsAsync();

        // Assert
        actualOverview.Items.Should().HaveCount(1);
    }

    // P13-T02: Fem egne rejser skal med i oversigten.
    [Fact]
    public async Task GetTripsAsync_WhenTheUserHasFiveTrips_ShouldReturnThoseTrips()
    {
        // Arrange
        List<TripSummaryDTO> storedTrips = new List<TripSummaryDTO>();
        TripSummaryDTO trip1 = new TripSummaryDTO { Id = 1, UserId = CurrentUserId };
        TripSummaryDTO trip2 = new TripSummaryDTO { Id = 2, UserId = CurrentUserId };
        TripSummaryDTO trip3 = new TripSummaryDTO { Id = 3, UserId = CurrentUserId };
        TripSummaryDTO trip4 = new TripSummaryDTO { Id = 4, UserId = CurrentUserId };
        TripSummaryDTO trip5 = new TripSummaryDTO { Id = 5, UserId = CurrentUserId };
        storedTrips.Add(trip1);
        storedTrips.Add(trip2);
        storedTrips.Add(trip3);
        storedTrips.Add(trip4);
        storedTrips.Add(trip5);

        PagedResultDTO<TripSummaryDTO> storedPage = new PagedResultDTO<TripSummaryDTO>();
        storedPage.Items = storedTrips;
        storedPage.TotalCount = storedTrips.Count;
        storedPage.PageNumber = PageNumber;
        storedPage.PageSize = PageSize;

        _trips.Setup(repository => repository.GetSummariesByUserAsync(CurrentUserId, null, null, PageNumber, PageSize)).ReturnsAsync(storedPage);

        // Act
        PagedResultDTO<GetTripsResponse> actualOverview = await _handler.GetTripsAsync();

        // Assert
        actualOverview.Items.Should().HaveCount(5);
    }

    // P13-T03: Kun andre brugere har rejser. Oversigten skal stadig være tom.
    [Fact]
    public async Task GetTripsAsync_WhenOnlyOtherUsersHaveTrips_ShouldReturnAnEmptyOverview()
    {
        // Arrange
        List<TripSummaryDTO> storedTrips = new List<TripSummaryDTO>();
        TripSummaryDTO trip = new TripSummaryDTO { Id = 1 };
        storedTrips.Add(trip);

        PagedResultDTO<TripSummaryDTO> storedPage = new PagedResultDTO<TripSummaryDTO>();
        storedPage.Items = storedTrips;
        storedPage.TotalCount = storedTrips.Count;
        storedPage.PageNumber = PageNumber;
        storedPage.PageSize = PageSize;

        _trips.Setup(repository => repository.GetSummariesByUserAsync(CurrentUserId, null, null, PageNumber, PageSize)).ReturnsAsync(storedPage);

        // Act
        PagedResultDTO<GetTripsResponse> actualOverview = await _handler.GetTripsAsync();

        // Assert
        actualOverview.Items.Should().BeEmpty();
    }
}
