using FluentAssertions;
using Moq;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.DTOs.Users;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;
using TravelApp.BusinessLogic.Handlers.ExternalLocations.GetExternalCityAndCountry;
using TravelApp.BusinessLogic.Interfaces.ExternalApiInterfaces;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.Blackbox.UsersTests.P15;

// P15-T01, P15-T02, P15-T03, P15-T04 and P15-T05.
// Black-box Testing - Equivalence Partitioning.
// Narrow Integration Testing - Database integration.
// Real repositories and SQL Server database.
// External Locations API is stubbed.
// Verifies that only the user's completed destination visits are returned.
[Collection("Database")]
public class GetTravelHistoryRepositoryTests : IAsyncLifetime
{
    private const int CopenhagenId = 2618425; // Copenagen Countries.Dev Id from https://countries.dev/place/2618425

    private readonly DatabaseFixture _databaseFixture;
    private readonly GetExternalCityAndCountryHandler _cities;

    public GetTravelHistoryRepositoryTests(DatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;

        // Stub returns predefined city and country data.
        ExternalCityDTO copenhagen = new ExternalCityDTO
        {
            ExternalCityId = CopenhagenId,
            Name = "Copenhagen",
            CountryCode = "DK"
        };

        ExternalCountryDTO denmark = new ExternalCountryDTO
        {
            Alpha2Code = "DK",
            Name = "Denmark",
            Region = "Europe",
            Subregion = "Northern Europe"
        };

        Mock<IExternalLocationsClient> externalLocationsClient = new Mock<IExternalLocationsClient>();
        externalLocationsClient.Setup(client => client.GetCityByIdAsync(CopenhagenId)).ReturnsAsync(copenhagen);
        externalLocationsClient.Setup(client => client.GetCountryByCodeAsync("DK")).ReturnsAsync(denmark);

        // Setup handler for external locations
        _cities = new GetExternalCityAndCountryHandler(externalLocationsClient.Object);
    }

    public async ValueTask InitializeAsync()
    {
        await _databaseFixture.ResetAsync();
    }

    public ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }

    // Test case: P15-T01
    // Test level: Narrow Integration Test
    // Why: Historikken læses fra en rigtig database. IExternalLocationsClient er en Stub, så kataloget ikke styrer resultatet.
    [Fact]
    public async Task GetTravelHistoryAsync_WhenTheUserHasNoTrips_ShouldReturnEmptyHistory()
    {
        // Arrange
        // - Create a new user with no trips - Anna
        int userId;
        await using (TravelDbContext userContext = _databaseFixture.CreateContext())
        {
            SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(userContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
            RegisterHandler registerHandler = new RegisterHandler(_cities, userAccountRepository, passwordHasher, TimeProvider.System);

            RegisterRequest newUser = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Korikova",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = "Abc123!"
            };

            userId = await registerHandler.RegisterAsync(newUser);
        }

        await using (TravelDbContext queryContext = _databaseFixture.CreateContext())
        {

            SqlUserRepository repository = new SqlUserRepository(queryContext);

            // Act
            List<TravelHistoryDTO> actualHistory = await repository.GetTravelHistoryAsync(userId);

            // Assert
            actualHistory.Should().BeEmpty();
        }
    }

    // Test case: P15-T01
    // Test level: Narrow Integration Test
    // Why: Historikken læses fra en rigtig database. IExternalLocationsClient er en Stub, så kataloget ikke styrer resultatet.
    [Fact]
    public async Task GetTravelHistoryAsync_WhenTheUserHasOnlyPlannedTrips_ShouldReturnEmptyHistory()
    {
        // Arrange
        // - Create a new user - Anna
        int userId;
        await using (TravelDbContext userContext = _databaseFixture.CreateContext())
        {
            SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(userContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
            RegisterHandler registerHandler = new RegisterHandler(_cities, userAccountRepository, passwordHasher, TimeProvider.System);

            RegisterRequest newUser = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Korikova",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = "Abc123!"
            };

            userId = await registerHandler.RegisterAsync(newUser);
        }

        // - Create a planned future trip for the new user Anna
        int year = 2027;
        int month = 7;
        int day = 1;
        int hour = 0;
        int minute = 0;
        int second = 0;
        int daysAfterStart = 30;
        DateTimeKind kind = DateTimeKind.Utc;

        DateTime plannedStart = new DateTime(year, month, day, hour, minute, second, kind);
        DateTime plannedEnd = plannedStart.AddDays(daysAfterStart);

        await using (TravelDbContext tripContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository tripRepository = new SqlTripRepository(tripContext);

            CreateTripDTO plannedTrip = new CreateTripDTO
            {
                StartDate = plannedStart,
                EndDate = plannedEnd,
                IsCompleted = false,
                Status = TripStatus.Planned
            };

            ImportedCityDTO rome = new ImportedCityDTO
            {
                ExternalCityId = 3169070,
                CityName = "Rome",
                CountryCode = "IT",
                CountryName = "Italy",
                ContinentName = "Europe"
            };

            int plannedTripId = await tripRepository.CreateTripForUserAsync(plannedTrip, userId);
            await tripRepository.AddCityToTripAsync(plannedTripId, rome);
        }

        await using (TravelDbContext queryContext = _databaseFixture.CreateContext())
        {
            SqlUserRepository repository = new SqlUserRepository(queryContext);

            // Act
            List<TravelHistoryDTO> actualHistory = await repository.GetTravelHistoryAsync(userId);

            // Assert
            actualHistory.Should().BeEmpty();
        }
    }

    // Test case: P15-T02
    // Test level: Narrow Integration Test
    // Why: Historikken læses fra en rigtig database. IExternalLocationsClient er en Stub, så kataloget ikke styrer resultatet.
    [Fact]
    public async Task GetTravelHistoryAsync_WhenTheUserHasACompletedVisit_ShouldReturnThatDestination()
    {
        // Arrange
        int year = 2024;
        int month = 6;
        int day = 10;
        int hour = 0;
        int minute = 0;
        int second = 0;
        int daysAfterStart = 30;
        DateTimeKind kind = DateTimeKind.Utc;

        DateTime completedStart = new DateTime(year, month, day, hour, minute, second, kind);
        DateTime completedEnd = completedStart.AddDays(daysAfterStart);

        // - Create a new user - Anna
        int userId;
        await using (TravelDbContext userContext = _databaseFixture.CreateContext())
        {
            SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(userContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
            RegisterHandler registerHandler = new RegisterHandler(_cities, userAccountRepository, passwordHasher, TimeProvider.System);

            RegisterRequest newUser = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Korikova",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = "Abc123!"
            };

            userId = await registerHandler.RegisterAsync(newUser);
        }

        // - Create a completed trip for the new user Anna
        int completedTripId;
        await using (TravelDbContext tripContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository tripRepository = new SqlTripRepository(tripContext);

            CreateTripDTO completedTrip = new CreateTripDTO
            {
                StartDate = completedStart,
                EndDate = completedEnd,
                IsCompleted = true,
                Status = TripStatus.Completed
            };

            ImportedCityDTO copenhagen = new ImportedCityDTO
            {
                ExternalCityId = CopenhagenId,
                CityName = "Copenhagen",
                CountryCode = "DK",
                CountryName = "Denmark",
                ContinentName = "Europe"
            };

            completedTripId = await tripRepository.CreateTripForUserAsync(completedTrip, userId);
            await tripRepository.AddCityToTripAsync(completedTripId, copenhagen);
        }

        TravelHistoryDTO expectedVisit = new TravelHistoryDTO
        {
            City = "Copenhagen",
            Country = "Denmark",
            TripId = completedTripId,
            StartDate = completedStart,
            EndDate = completedEnd
        };

        List<TravelHistoryDTO> expectedHistory = new List<TravelHistoryDTO>();
        expectedHistory.Add(expectedVisit);

        await using (TravelDbContext queryContext = _databaseFixture.CreateContext())
        {
            SqlUserRepository repository = new SqlUserRepository(queryContext);

            // Act
            List<TravelHistoryDTO> actualHistory = await repository.GetTravelHistoryAsync(userId);

            // Assert
            actualHistory.Should().BeEquivalentTo(expectedHistory);
        }
    }

    // Test case: P15-T03
    // Test level: Narrow Integration Test
    // Why: Historikken læses fra en rigtig database. IExternalLocationsClient er en Stub, så kataloget ikke styrer resultatet.
    [Fact]
    public async Task GetTravelHistoryAsync_WhenTheUserHasACompletedVisitAndAPlannedTrip_ShouldReturnOnlyTheCompletedVisit()
    {
        // Arrange
        int completedYear = 2024;
        int completedMonth = 6;
        int completedDay = 10;
        int plannedYear = 2027;
        int plannedMonth = 7;
        int plannedDay = 1;
        int hour = 0;
        int minute = 0;
        int second = 0;
        int daysAfterStart = 30;
        DateTimeKind kind = DateTimeKind.Utc;

        DateTime completedStart = new DateTime(completedYear, completedMonth, completedDay, hour, minute, second, kind);
        DateTime completedEnd = completedStart.AddDays(daysAfterStart);
        DateTime plannedStart = new DateTime(plannedYear, plannedMonth, plannedDay, hour, minute, second, kind);
        DateTime plannedEnd = plannedStart.AddDays(daysAfterStart);

        // - Create a new user - Anna
        int userId;
        await using (TravelDbContext userContext = _databaseFixture.CreateContext())
        {
            SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(userContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
            RegisterHandler registerHandler = new RegisterHandler(_cities, userAccountRepository, passwordHasher, TimeProvider.System);

            RegisterRequest newUser = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Korikova",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = "Abc123!"
            };

            userId = await registerHandler.RegisterAsync(newUser);
        }

        // - Create a completed Copenhagen trip and a planned Rome trip for Anna
        int completedTripId;
        await using (TravelDbContext tripContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository tripRepository = new SqlTripRepository(tripContext);

            CreateTripDTO completedTrip = new CreateTripDTO
            {
                StartDate = completedStart,
                EndDate = completedEnd,
                IsCompleted = true,
                Status = TripStatus.Completed
            };

            ImportedCityDTO copenhagen = new ImportedCityDTO
            {
                ExternalCityId = CopenhagenId,
                CityName = "Copenhagen",
                CountryCode = "DK",
                CountryName = "Denmark",
                ContinentName = "Europe"
            };

            CreateTripDTO plannedTrip = new CreateTripDTO
            {
                StartDate = plannedStart,
                EndDate = plannedEnd,
                IsCompleted = false,
                Status = TripStatus.Planned
            };

            ImportedCityDTO rome = new ImportedCityDTO
            {
                ExternalCityId = 3169070,
                CityName = "Rome",
                CountryCode = "IT",
                CountryName = "Italy",
                ContinentName = "Europe"
            };

            completedTripId = await tripRepository.CreateTripForUserAsync(completedTrip, userId);
            await tripRepository.AddCityToTripAsync(completedTripId, copenhagen);

            int plannedTripId = await tripRepository.CreateTripForUserAsync(plannedTrip, userId);
            await tripRepository.AddCityToTripAsync(plannedTripId, rome);
        }

        TravelHistoryDTO expectedVisit = new TravelHistoryDTO
        {
            City = "Copenhagen",
            Country = "Denmark",
            TripId = completedTripId,
            StartDate = completedStart,
            EndDate = completedEnd
        };

        List<TravelHistoryDTO> expectedHistory = new List<TravelHistoryDTO>();
        expectedHistory.Add(expectedVisit);

        await using (TravelDbContext queryContext = _databaseFixture.CreateContext())
        {
            SqlUserRepository repository = new SqlUserRepository(queryContext);

            // Act
            List<TravelHistoryDTO> actualHistory = await repository.GetTravelHistoryAsync(userId);

            // Assert
            actualHistory.Should().BeEquivalentTo(expectedHistory);
        }
    }

    // Test case: P15-T04
    // Test level: Narrow Integration Test
    // Why: Historikken læses fra en rigtig database. IExternalLocationsClient er en Stub, så kataloget ikke styrer resultatet.
    [Fact]
    public async Task GetTravelHistoryAsync_WhenTheUserHasAStartedTrip_ShouldReturnEmptyHistory()
    {
        // Arrange
        int year = 2026;
        int month = 11;
        int day = 1;
        int hour = 0;
        int minute = 0;
        int second = 0;
        int daysAfterStart = 30;
        DateTimeKind kind = DateTimeKind.Utc;

        DateTime startedStart = new DateTime(year, month, day, hour, minute, second, kind);
        DateTime startedEnd = startedStart.AddDays(daysAfterStart);

        // - Create a new user - Anna
        int userId;
        await using (TravelDbContext userContext = _databaseFixture.CreateContext())
        {
            SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(userContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
            RegisterHandler registerHandler = new RegisterHandler(_cities, userAccountRepository, passwordHasher, TimeProvider.System);

            RegisterRequest newUser = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Korikova",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = "Abc123!"
            };

            userId = await registerHandler.RegisterAsync(newUser);
        }

        // - Create a started trip for the new user Anna
        await using (TravelDbContext tripContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository tripRepository = new SqlTripRepository(tripContext);

            CreateTripDTO startedTrip = new CreateTripDTO
            {
                StartDate = startedStart,
                EndDate = startedEnd,
                IsCompleted = false,
                Status = TripStatus.Started
            };

            ImportedCityDTO copenhagen = new ImportedCityDTO
            {
                ExternalCityId = CopenhagenId,
                CityName = "Copenhagen",
                CountryCode = "DK",
                CountryName = "Denmark",
                ContinentName = "Europe"
            };

            int startedTripId = await tripRepository.CreateTripForUserAsync(startedTrip, userId);
            await tripRepository.AddCityToTripAsync(startedTripId, copenhagen);
        }

        await using (TravelDbContext queryContext = _databaseFixture.CreateContext())
        {
            SqlUserRepository repository = new SqlUserRepository(queryContext);

            // Act
            List<TravelHistoryDTO> actualHistory = await repository.GetTravelHistoryAsync(userId);

            // Assert
            actualHistory.Should().BeEmpty();
        }
    }

    // Test case: P15-T05
    // Test level: Narrow Integration Test
    // Why: Historikken læses fra en rigtig database. IExternalLocationsClient er en Stub, så kataloget ikke styrer resultatet.
    [Fact]
    public async Task GetTravelHistoryAsync_WhenOnlyAnotherUserHasCompletedVisits_ShouldReturnEmptyHistory()
    {
        // Arrange
        int year = 2024;
        int month = 6;
        int day = 10;
        int hour = 0;
        int minute = 0;
        int second = 0;
        int daysAfterStart = 30;
        DateTimeKind kind = DateTimeKind.Utc;

        DateTime completedStart = new DateTime(year, month, day, hour, minute, second, kind);
        DateTime completedEnd = completedStart.AddDays(daysAfterStart);

        // - Create a new user who is the owner of the trip - Anna
        int ownerId;
        await using (TravelDbContext ownerContext = _databaseFixture.CreateContext())
        {
            SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(ownerContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
            RegisterHandler ownerRegisterHandler = new RegisterHandler(_cities, userAccountRepository, passwordHasher, TimeProvider.System);

            RegisterRequest newUser = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Korikova",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = "Abc123!"
            };

            ownerId = await ownerRegisterHandler.RegisterAsync(newUser);
        }

        // - Create a new user who is not the owner of the trip - Bella
        int otherUserId;
        await using (TravelDbContext otherUserContext = _databaseFixture.CreateContext())
        {
            SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(otherUserContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
            RegisterHandler otherUserRegisterHandler = new RegisterHandler(_cities, userAccountRepository, passwordHasher, TimeProvider.System);

            RegisterRequest otherUser = new RegisterRequest
            {
                FirstName = "Bella",
                LastName = "Jean",
                Birthday = new DateOnly(1992, 5, 5),
                UserName = "bella456",
                ExternalCityId = CopenhagenId,
                Password = "Cba321!"
            };

            otherUserId = await otherUserRegisterHandler.RegisterAsync(otherUser);
        }

        // - Create a completed trip for Bella
        await using (TravelDbContext tripContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository tripRepository = new SqlTripRepository(tripContext);

            CreateTripDTO otherUserCompletedTrip = new CreateTripDTO
            {
                StartDate = completedStart,
                EndDate = completedEnd,
                IsCompleted = true,
                Status = TripStatus.Completed
            };

            ImportedCityDTO copenhagen = new ImportedCityDTO
            {
                ExternalCityId = CopenhagenId,
                CityName = "Copenhagen",
                CountryCode = "DK",
                CountryName = "Denmark",
                ContinentName = "Europe"
            };

            int otherUserCompletedTripId = await tripRepository.CreateTripForUserAsync(otherUserCompletedTrip, otherUserId);
            await tripRepository.AddCityToTripAsync(otherUserCompletedTripId, copenhagen);
        }

        await using (TravelDbContext queryContext = _databaseFixture.CreateContext())
        {
            SqlUserRepository repository = new SqlUserRepository(queryContext);

            // Act
            List<TravelHistoryDTO> actualHistory = await repository.GetTravelHistoryAsync(ownerId);

            // Assert
            actualHistory.Should().BeEmpty();
        }
    }
}
