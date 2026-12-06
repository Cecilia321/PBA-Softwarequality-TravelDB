using FluentAssertions;
using Moq;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.DTOs.Pagination;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Handlers.Trips.GetTrip;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.TripsTests.P13;

/// <summary>Black-box database tests for P13 (oversigt over egne rejser, FR-08).</summary>
[Collection("Database")]
public class GetTripsHandlerTests : IAsyncLifetime
{
    private readonly DatabaseFixture _databaseFixture;

    public GetTripsHandlerTests(DatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;
    }

    public async ValueTask InitializeAsync()
    {
        await _databaseFixture.ResetAsync();
    }

    public ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }

    // P13-T01: 0 egne, 0 andres giver en tom oversigt.
    [Fact]
    public async Task GetTripsAsync_WhenNobodyHasTrips_ShouldReturnAnEmptyOverview()
    {
        // Arrange
        int userId;

        ImportedCityDTO homeCity = new ImportedCityDTO
        {
            ExternalCityId = 2618425,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        await using (TravelDbContext userContext = _databaseFixture.CreateContext())
        {
            SqlUserAccountRepository accounts = new SqlUserAccountRepository(userContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();

            NewAccount account = new NewAccount(
                FirstName: "Anna",
                LastName: "Jensen",
                Birthday: new DateOnly(2000, 5, 10),
                CreatedAt: new DateTime(2026, 12, 3),
                HomeCity: homeCity,
                UserName: "Anna_Jensen",
                NormalizedUserName: "ANNA_JENSEN",
                PasswordHash: passwordHasher.Hash("Minpersonligkode")
            );

            User user = await accounts.CreateAsync(account);
            userId = user.Id;
        }

        Mock<ICurrentUser> currentUser = new Mock<ICurrentUser>();
        currentUser.Setup(user => user.UserId).Returns(userId);
        currentUser.Setup(user => user.IsAdmin).Returns(false);

        await using TravelDbContext tripContext = _databaseFixture.CreateContext();
        SqlTripRepository trips = new SqlTripRepository(tripContext);
        GetTripsHandler handler = new GetTripsHandler(trips, currentUser.Object);

        // Act
        PagedResultDTO<GetTripsResponse> actualOverview = await handler.GetTripsAsync();

        // Assert
        actualOverview.Items.Should().BeEmpty();
    }

    // P13-T02: 1 egen rejse skal med i oversigten.
    [Fact]
    public async Task GetTripsAsync_WhenTheUserHasOneTrip_ShouldReturnThatTrip()
    {
        // Arrange
        int userId;

        ImportedCityDTO homeCity = new ImportedCityDTO
        {
            ExternalCityId = 2618425,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        await using (TravelDbContext userContext = _databaseFixture.CreateContext())
        {
            SqlUserAccountRepository accounts = new SqlUserAccountRepository(userContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();

            NewAccount account = new NewAccount(
                FirstName: "Anna",
                LastName: "Jensen",
                Birthday: new DateOnly(2000, 5, 10),
                CreatedAt: new DateTime(2026, 12, 3),
                HomeCity: homeCity,
                UserName: "Anna_Jensen",
                NormalizedUserName: "ANNA_JENSEN",
                PasswordHash: passwordHasher.Hash("Minpersonligkode")
            );

            User user = await accounts.CreateAsync(account);
            userId = user.Id;
        }

        await using (TravelDbContext setupContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository tripRepository = new SqlTripRepository(setupContext);

            CreateTripDTO trip = new CreateTripDTO()
            {
                IsCompleted = false,
                Status = TripStatus.Planned
            };
            await tripRepository.CreateTripForUserAsync(trip, userId);
        }

        Mock<ICurrentUser> currentUser = new Mock<ICurrentUser>();
        currentUser.Setup(user => user.UserId).Returns(userId);
        currentUser.Setup(user => user.IsAdmin).Returns(false);

        await using TravelDbContext tripContext = _databaseFixture.CreateContext();
        SqlTripRepository trips = new SqlTripRepository(tripContext);
        GetTripsHandler handler = new GetTripsHandler(trips, currentUser.Object);

        // Act
        PagedResultDTO<GetTripsResponse> actualOverview = await handler.GetTripsAsync();

        // Assert
        actualOverview.Items.Should().HaveCount(1);
    }

    // P13-T02: 5 egne rejser skal med i oversigten.
    [Fact]
    public async Task GetTripsAsync_WhenTheUserHasFiveTrips_ShouldReturnThoseTrips()
    {
        // Arrange
        int userId;

        ImportedCityDTO homeCity = new ImportedCityDTO
        {
            ExternalCityId = 2618425,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        await using (TravelDbContext userContext = _databaseFixture.CreateContext())
        {
            SqlUserAccountRepository accounts = new SqlUserAccountRepository(userContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();

            NewAccount account = new NewAccount(
                FirstName: "Anna",
                LastName: "Jensen",
                Birthday: new DateOnly(2000, 5, 10),
                CreatedAt: new DateTime(2026, 12, 3),
                HomeCity: homeCity,
                UserName: "Anna_Jensen",
                NormalizedUserName: "ANNA_JENSEN",
                PasswordHash: passwordHasher.Hash("Minpersonligkode")
            );

            User user = await accounts.CreateAsync(account);
            userId = user.Id;
        }

        await using (TravelDbContext setupContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository tripRepository = new SqlTripRepository(setupContext);

            CreateTripDTO firstTrip = new CreateTripDTO()
            {
                IsCompleted = false,
                Status = TripStatus.Planned
            };

            CreateTripDTO secondTrip = new CreateTripDTO()
            {
                IsCompleted = false,
                Status = TripStatus.Planned
            };

            CreateTripDTO thirdTrip = new CreateTripDTO()
            {
                IsCompleted = false,
                Status = TripStatus.Planned
            };

            CreateTripDTO fourthTrip = new CreateTripDTO()
            {
                IsCompleted = false,
                Status = TripStatus.Planned
            };

            CreateTripDTO fifthTrip = new CreateTripDTO()
            {
                IsCompleted = false,
                Status = TripStatus.Planned
            };

            await tripRepository.CreateTripForUserAsync(firstTrip, userId);
            await tripRepository.CreateTripForUserAsync(secondTrip, userId);
            await tripRepository.CreateTripForUserAsync(thirdTrip, userId);
            await tripRepository.CreateTripForUserAsync(fourthTrip, userId);
            await tripRepository.CreateTripForUserAsync(fifthTrip, userId);
        }

        Mock<ICurrentUser> currentUser = new Mock<ICurrentUser>();
        currentUser.Setup(user => user.UserId).Returns(userId);
        currentUser.Setup(user => user.IsAdmin).Returns(false);

        await using TravelDbContext tripContext = _databaseFixture.CreateContext();
        SqlTripRepository trips = new SqlTripRepository(tripContext);
        GetTripsHandler handler = new GetTripsHandler(trips, currentUser.Object);

        // Act
        PagedResultDTO<GetTripsResponse> actualOverview = await handler.GetTripsAsync();

        // Assert
        actualOverview.Items.Should().HaveCount(5);
    }

    // P13-T03: 0 egne, 3 andres giver en tom oversigt.
    [Fact]
    public async Task GetTripsAsync_WhenOnlyOtherUsersHaveTrips_ShouldReturnAnEmptyOverview()
    {
        // Arrange
        int userId;
        int otherUserId;

        ImportedCityDTO homeCity = new ImportedCityDTO
        {
            ExternalCityId = 2618425,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        await using (TravelDbContext userContext = _databaseFixture.CreateContext())
        {
            SqlUserAccountRepository accounts = new SqlUserAccountRepository(userContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();

            NewAccount account = new NewAccount(
                FirstName: "Anna",
                LastName: "Jensen",
                Birthday: new DateOnly(2000, 5, 10),
                CreatedAt: new DateTime(2026, 12, 3),
                HomeCity: homeCity,
                UserName: "Anna_Jensen",
                NormalizedUserName: "ANNA_JENSEN",
                PasswordHash: passwordHasher.Hash("Minpersonligkode")
            );

            NewAccount otherAccount = new NewAccount(
                FirstName: "Bella",
                LastName: "Hansen",
                Birthday: new DateOnly(1992, 5, 5),
                CreatedAt: new DateTime(2026, 12, 3),
                HomeCity: homeCity,
                UserName: "Bella_Hansen",
                NormalizedUserName: "BELLA_HANSEN",
                PasswordHash: passwordHasher.Hash("Minpersonligkode")
            );

            User user = await accounts.CreateAsync(account);
            User otherUser = await accounts.CreateAsync(otherAccount);
            userId = user.Id;
            otherUserId = otherUser.Id;
        }

        await using (TravelDbContext setupContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository tripRepository = new SqlTripRepository(setupContext);

            CreateTripDTO firstTrip = new CreateTripDTO()
            {
                IsCompleted = false,
                Status = TripStatus.Planned
            };

            CreateTripDTO secondTrip = new CreateTripDTO()
            {
                IsCompleted = false,
                Status = TripStatus.Planned
            };

            CreateTripDTO thirdTrip = new CreateTripDTO()
            {
                IsCompleted = false,
                Status = TripStatus.Planned
            };

            await tripRepository.CreateTripForUserAsync(firstTrip, otherUserId);
            await tripRepository.CreateTripForUserAsync(secondTrip, otherUserId);
            await tripRepository.CreateTripForUserAsync(thirdTrip, otherUserId);
        }

        Mock<ICurrentUser> currentUser = new Mock<ICurrentUser>();
        currentUser.Setup(user => user.UserId).Returns(userId);
        currentUser.Setup(user => user.IsAdmin).Returns(false);

        await using TravelDbContext tripContext = _databaseFixture.CreateContext();
        SqlTripRepository trips = new SqlTripRepository(tripContext);
        GetTripsHandler handler = new GetTripsHandler(trips, currentUser.Object);

        // Act
        PagedResultDTO<GetTripsResponse> actualOverview = await handler.GetTripsAsync();

        // Assert
        actualOverview.Items.Should().BeEmpty();
    }
}
