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
using TravelApp.IntegrationTests;

namespace TravelApp.IntegrationTests.TripsTests.P13;

/// <summary>
/// P13-T01
/// P13-T02
/// P13-T03
/// </summary>
[Collection("Database")]
public class GetTripsHandlerTests : IAsyncLifetime
{
    private readonly DatabaseFixture _databaseFixture;
    private readonly Mock<ICurrentUser> _currentUser;

    public GetTripsHandlerTests(DatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;

        _currentUser = new Mock<ICurrentUser>();
        _currentUser.Setup(user => user.IsAdmin).Returns(false);
    }

    public async ValueTask InitializeAsync()
    {
        await _databaseFixture.ResetAsync();
    }

    public ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }

    // Test case: P13-T01
    // Test level: Narrow Integration Test
    // Why: Vi bruger en rigtig database, så filtreringen på ejer bliver prøvet i SQL. ICurrentUser er en Stub for den indloggede bruger.
    [Fact]
    public async Task GetTripsAsync_WhenNobodyHasTrips_ShouldReturnAnEmptyOverview()
    {
        // Arrange
        int userId;

        int birthdayYear = 2000;
        int birthdayMonth = 5;
        int birthdayDay = 10;
        DateOnly birthday = new DateOnly(birthdayYear, birthdayMonth, birthdayDay);

        int createdYear = 2026;
        int createdMonth = 12;
        int createdDay = 3;
        DateTime createdAt = new DateTime(createdYear, createdMonth, createdDay);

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
                Birthday: birthday,
                CreatedAt: createdAt,
                HomeCity: homeCity,
                UserName: "Anna_Jensen",
                NormalizedUserName: "ANNA_JENSEN",
                PasswordHash: passwordHasher.Hash("Minpersonligkode")
            );

            User user = await accounts.CreateAsync(account);
            userId = user.Id;
        }

        _currentUser.Setup(user => user.UserId).Returns(userId);

        await using (TravelDbContext tripContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository trips = new SqlTripRepository(tripContext);
            GetTripsHandler handler = new GetTripsHandler(trips, _currentUser.Object);

            // Act
            PagedResultDTO<GetTripsResponse> actualOverview = await handler.GetTripsAsync();

            // Assert
            actualOverview.Items.Should().BeEmpty();
        }
    }

    // Test case: P13-T02
    // Test level: Narrow Integration Test
    // Why: Vi bruger en rigtig database, så filtreringen på ejer bliver prøvet i SQL. ICurrentUser er en Stub for den indloggede bruger.
    [Fact]
    public async Task GetTripsAsync_WhenTheUserHasOneTrip_ShouldReturnThatTrip()
    {
        // Arrange
        int userId;

        int birthdayYear = 2000;
        int birthdayMonth = 5;
        int birthdayDay = 10;
        DateOnly birthday = new DateOnly(birthdayYear, birthdayMonth, birthdayDay);

        int createdYear = 2026;
        int createdMonth = 12;
        int createdDay = 3;
        DateTime createdAt = new DateTime(createdYear, createdMonth, createdDay);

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
                Birthday: birthday,
                CreatedAt: createdAt,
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

        _currentUser.Setup(user => user.UserId).Returns(userId);

        await using (TravelDbContext tripContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository trips = new SqlTripRepository(tripContext);
            GetTripsHandler handler = new GetTripsHandler(trips, _currentUser.Object);

            // Act
            PagedResultDTO<GetTripsResponse> actualOverview = await handler.GetTripsAsync();

            // Assert
            actualOverview.Items.Should().HaveCount(1);
        }
    }

    // Test case: P13-T02
    // Test level: Narrow Integration Test
    // Why: Vi bruger en rigtig database, så filtreringen på ejer bliver prøvet i SQL. ICurrentUser er en Stub for den indloggede bruger.
    [Fact]
    public async Task GetTripsAsync_WhenTheUserHasFiveTrips_ShouldReturnThoseTrips()
    {
        // Arrange
        int userId;

        int birthdayYear = 2000;
        int birthdayMonth = 5;
        int birthdayDay = 10;
        DateOnly birthday = new DateOnly(birthdayYear, birthdayMonth, birthdayDay);

        int createdYear = 2026;
        int createdMonth = 12;
        int createdDay = 3;
        DateTime createdAt = new DateTime(createdYear, createdMonth, createdDay);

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
                Birthday: birthday,
                CreatedAt: createdAt,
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

        _currentUser.Setup(user => user.UserId).Returns(userId);

        await using (TravelDbContext tripContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository trips = new SqlTripRepository(tripContext);
            GetTripsHandler handler = new GetTripsHandler(trips, _currentUser.Object);

            // Act
            PagedResultDTO<GetTripsResponse> actualOverview = await handler.GetTripsAsync();

            // Assert
            actualOverview.Items.Should().HaveCount(5);
        }
    }

    // Test case: P13-T03
    // Test level: Narrow Integration Test
    // Why: Vi bruger en rigtig database, så filtreringen på ejer bliver prøvet i SQL. ICurrentUser er en Stub for den indloggede bruger.
    [Fact]
    public async Task GetTripsAsync_WhenOnlyOtherUsersHaveTrips_ShouldReturnAnEmptyOverview()
    {
        // Arrange
        int userId;
        int otherUserId;

        int birthdayYear = 2000;
        int birthdayMonth = 5;
        int birthdayDay = 10;
        DateOnly birthday = new DateOnly(birthdayYear, birthdayMonth, birthdayDay);

        int otherBirthdayYear = 1992;
        int otherBirthdayMonth = 5;
        int otherBirthdayDay = 5;
        DateOnly otherBirthday = new DateOnly(otherBirthdayYear, otherBirthdayMonth, otherBirthdayDay);

        int createdYear = 2026;
        int createdMonth = 12;
        int createdDay = 3;
        DateTime createdAt = new DateTime(createdYear, createdMonth, createdDay);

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
                Birthday: birthday,
                CreatedAt: createdAt,
                HomeCity: homeCity,
                UserName: "Anna_Jensen",
                NormalizedUserName: "ANNA_JENSEN",
                PasswordHash: passwordHasher.Hash("Minpersonligkode")
            );

            NewAccount otherAccount = new NewAccount(
                FirstName: "Bella",
                LastName: "Hansen",
                Birthday: otherBirthday,
                CreatedAt: createdAt,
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

        _currentUser.Setup(user => user.UserId).Returns(userId);

        await using (TravelDbContext tripContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository trips = new SqlTripRepository(tripContext);
            GetTripsHandler handler = new GetTripsHandler(trips, _currentUser.Object);

            // Act
            PagedResultDTO<GetTripsResponse> actualOverview = await handler.GetTripsAsync();

            // Assert
            actualOverview.Items.Should().BeEmpty();
        }
    }
}
