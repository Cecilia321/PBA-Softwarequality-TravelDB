using FluentAssertions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Moq;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.TripsTests;

[Collection("Database")]
public class TripConstraintTests : IAsyncLifetime
{
    private const int CopenhagenId = 2618425;

    private readonly DatabaseFixture _db;
    private readonly GetExternalCityAndCountryHandler _cities;

    public TripConstraintTests(DatabaseFixture db)
    {
        _db = db;

        // Only the external locations API is faked. Repositories, hasher and database are real.
        Mock<IExternalLocationsClient> locations = new Mock<IExternalLocationsClient>();
        locations
            .Setup(client => client.GetCityByIdAsync(CopenhagenId))
            .ReturnsAsync(new ExternalCityDTO
            {
                ExternalCityId = CopenhagenId,
                Name = "Copenhagen",
                CountryCode = "DK"
            });
        locations
            .Setup(client => client.GetCountryByCodeAsync("DK"))
            .ReturnsAsync(new ExternalCountryDTO
            {
                Alpha2Code = "DK",
                Name = "Denmark",
                Region = "Europe",
                Subregion = "Northern Europe"
            });

        _cities = new GetExternalCityAndCountryHandler(locations.Object);
    }

    public async ValueTask InitializeAsync() => await _db.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    #region CK_Trip_DateRange constraint

    // CK_Trip_DateRange: valid combinations (offsets are days from a base date)
    [Theory]
    [InlineData(0, 1)]       // boundary: exactly one day later
    [InlineData(0, 5)]
    [InlineData(null, 5)]    // missing start date
    [InlineData(0, null)]    // missing end date
    [InlineData(null, null)]
    public async Task CreateTripForUserAsync_ValidEndDate_StoresTrip(int? startOffset, int? endOffset)
    {
        // Arrange: a user that owns the trip
        int userId;
        await using (var userContext = _db.CreateContext())
        {
            SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(userContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
            RegisterHandler registerHandler = new RegisterHandler(_cities, userAccountRepository, passwordHasher, TimeProvider.System);

            userId = await registerHandler.RegisterAsync(new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = "Abc123!"
            });
        }

        DateTime baseDate = new DateTime(2027, 1, 10);
        DateTime? startDate = startOffset is null ? null : baseDate.AddDays(startOffset.Value);
        DateTime? endDate = endOffset is null ? null : baseDate.AddDays(endOffset.Value);

        // Act
        int tripId;
        await using (var tripContext = _db.CreateContext())
        {
            var tripRepository = new SqlTripRepository(tripContext);

            tripId = await tripRepository.CreateTripForUserAsync(new CreateTripDTO
            {
                StartDate = startDate,
                EndDate = endDate,
                IsCompleted = false,
                Status = TripStatus.Planned
            }, userId);
        }

        // Assert
        await using var verifyContext = _db.CreateContext();
        int storedTrips = await verifyContext.Trips.CountAsync(trip => trip.Id == tripId, TestContext.Current.CancellationToken);

        storedTrips.Should().Be(1);
    }

    // CK_Trip_DateRange: invalid combinations
    [Theory]
    [InlineData(0, 0)]       // boundary: same day
    [InlineData(0, -1)]      // boundary: one day before the start
    [InlineData(10, 2)]
    public async Task CreateTripForUserAsync_InvalidEndDate_ViolatesConstraintAndStoresNothing(int startOffset, int endOffset)
    {
        // Arrange: a user that owns the trip
        int userId;
        await using (var userContext = _db.CreateContext())
        {
            SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(userContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
            RegisterHandler registerHandler = new RegisterHandler(_cities, userAccountRepository, passwordHasher, TimeProvider.System);

            userId = await registerHandler.RegisterAsync(new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = "Abc123!"
            });
        }

        DateTime baseDate = new DateTime(2027, 1, 10);

        // Act
        await using var tripContext = _db.CreateContext();
        var tripRepository = new SqlTripRepository(tripContext);

        Func<Task> act = () => tripRepository.CreateTripForUserAsync(new CreateTripDTO
        {
            StartDate = baseDate.AddDays(startOffset),
            EndDate = baseDate.AddDays(endOffset),
            IsCompleted = false,
            Status = TripStatus.Planned
        }, userId);

        // Assert: the database rejects it because of CK_Trip_DateRange
        DbUpdateException exception = (await act.Should().ThrowAsync<DbUpdateException>()).Which;
        SqlException sqlException = exception.InnerException.Should().BeOfType<SqlException>().Subject;
        sqlException.Number.Should().Be(547);
        sqlException.Message.Should().Contain("CK_Trip_DateRange");

        await using var verifyContext = _db.CreateContext();
        int storedTrips = await verifyContext.Trips.CountAsync(TestContext.Current.CancellationToken);

        storedTrips.Should().Be(0);
    }
    #endregion

    #region CK_Trip_TripStatus constraint

    // CK_Trip_TripStatus: the three defined statuses are accepted
    [Theory]
    [InlineData(TripStatus.Planned)]
    [InlineData(TripStatus.Started)]
    [InlineData(TripStatus.Completed)]
    public async Task CreateTripForUserAsync_WhenStatusIsDefined_StoresTrip(TripStatus status)
    {
        // Arrange: a user that owns the trip
        int userId;
        await using (var userContext = _db.CreateContext())
        {
            SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(userContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
            RegisterHandler registerHandler = new RegisterHandler(_cities, userAccountRepository, passwordHasher, TimeProvider.System);

            userId = await registerHandler.RegisterAsync(new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = "Abc123!"
            });
        }

        // Act
        int tripId;
        await using (var tripContext = _db.CreateContext())
        {
            var tripRepository = new SqlTripRepository(tripContext);

            tripId = await tripRepository.CreateTripForUserAsync(new CreateTripDTO
            {
                IsCompleted = status == TripStatus.Completed,
                Status = status
            }, userId);
        }

        // Assert: the status is stored as given
        await using var verifyContext = _db.CreateContext();
        TripStatus storedStatus = await verifyContext.Trips
            .Where(trip => trip.Id == tripId)
            .Select(trip => trip.Status)
            .SingleAsync(TestContext.Current.CancellationToken);

        storedStatus.Should().Be(status);
    }

    // CK_Trip_TripStatus: values outside 0-2 are rejected
    [Theory]
    [InlineData(-1)]   // boundary below
    [InlineData(3)]    // boundary above
    [InlineData(99)]
    public async Task CreateTripForUserAsync_WhenStatusIsNotDefined_ViolatesConstraintAndStoresNothing(int statusValue)
    {
        // Arrange: a user that owns the trip
        int userId;
        await using (var userContext = _db.CreateContext())
        {
            SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(userContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
            RegisterHandler registerHandler = new RegisterHandler(_cities, userAccountRepository, passwordHasher, TimeProvider.System);

            userId = await registerHandler.RegisterAsync(new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = "Abc123!"
            });
        }

        // Act
        await using var tripContext = _db.CreateContext();
        var tripRepository = new SqlTripRepository(tripContext);

        Func<Task> act = () => tripRepository.CreateTripForUserAsync(new CreateTripDTO
        {
            IsCompleted = false,
            Status = (TripStatus)statusValue
        }, userId);

        // Assert: the database rejects it because of CK_Trip_TripStatus
        DbUpdateException exception = (await act.Should().ThrowAsync<DbUpdateException>()).Which;
        SqlException sqlException = exception.InnerException.Should().BeOfType<SqlException>().Subject;
        sqlException.Number.Should().Be(547);
        sqlException.Message.Should().Contain("CK_Trip_TripStatus");

        await using var verifyContext = _db.CreateContext();
        int storedTrips = await verifyContext.Trips.CountAsync(TestContext.Current.CancellationToken);

        storedTrips.Should().Be(0);
    }

    #endregion

    #region FK_Trip_User_UserId (ON DELETE CASCADE): deleting a user deletes all of that user's trips 

    [Fact]
    public async Task DeleteUser_WhenUserHasTrips_DeletesTheirTripsAndKeepsOthers()
    {
        // Arrange: two users, each registered through the real handler
        int annaId;
        int bellaId;
        await using (var annaContext = _db.CreateContext())
        {
            SqlUserAccountRepository annaAccountRepository = new SqlUserAccountRepository(annaContext);
            AspNetPasswordHasher annaPasswordHasher = new AspNetPasswordHasher();
            RegisterHandler annaHandler = new RegisterHandler(_cities, annaAccountRepository, annaPasswordHasher, TimeProvider.System);

            annaId = await annaHandler.RegisterAsync(new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = "Abc123!"
            });
        }

        await using (var bellaContext = _db.CreateContext())
        {
            SqlUserAccountRepository bellaAccountRepository = new SqlUserAccountRepository(bellaContext);
            AspNetPasswordHasher bellaPasswordHasher = new AspNetPasswordHasher();
            RegisterHandler bellaHandler = new RegisterHandler(_cities, bellaAccountRepository, bellaPasswordHasher, TimeProvider.System);

            bellaId = await bellaHandler.RegisterAsync(new RegisterRequest
            {
                FirstName = "Bella",
                LastName = "Jensen",
                Birthday = new DateOnly(1992, 5, 5),
                UserName = "bella456",
                ExternalCityId = CopenhagenId,
                Password = "Abc123!"
            });
        }

        // Arrange: Anna has two trips, Bella has one
        await using (var tripContext = _db.CreateContext())
        {
            var tripRepository = new SqlTripRepository(tripContext);

            await tripRepository.CreateTripForUserAsync(new CreateTripDTO { IsCompleted = false, Status = TripStatus.Planned }, annaId);
            await tripRepository.CreateTripForUserAsync(new CreateTripDTO { IsCompleted = false, Status = TripStatus.Planned }, annaId);
            await tripRepository.CreateTripForUserAsync(new CreateTripDTO { IsCompleted = false, Status = TripStatus.Planned }, bellaId);
        }

        // Act: delete Anna's user row
        await using (var deleteContext = _db.CreateContext())
        {
            await deleteContext.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM dbo.[User] WHERE Id = {annaId}", TestContext.Current.CancellationToken);
        }

        // Assert: Anna's trips are gone, Bella's trip is untouched
        await using var verifyContext = _db.CreateContext();
        int annasTrips = await verifyContext.Trips.CountAsync(trip => trip.UserId == annaId, TestContext.Current.CancellationToken);
        int bellasTrips = await verifyContext.Trips.CountAsync(trip => trip.UserId == bellaId, TestContext.Current.CancellationToken);

        annasTrips.Should().Be(0);
        bellasTrips.Should().Be(1);
    }

    // FK_Trip_User_UserId: a trip cannot belong to a user that does not exist
    [Fact]
    public async Task CreateTripForUserAsync_WhenUserDoesNotExist_ViolatesForeignKeyAndStoresNothing()
    {
        // Act
        await using var tripContext = _db.CreateContext();
        var tripRepository = new SqlTripRepository(tripContext);

        Func<Task> act = () => tripRepository.CreateTripForUserAsync(new CreateTripDTO
        {
            IsCompleted = false,
            Status = TripStatus.Planned
        }, 99999);

        // Assert
        DbUpdateException exception = (await act.Should().ThrowAsync<DbUpdateException>()).Which;
        SqlException sqlException = exception.InnerException.Should().BeOfType<SqlException>().Subject;
        sqlException.Number.Should().Be(547);
        sqlException.Message.Should().Contain("FK_Trip_User_UserId");

        await using var verifyContext = _db.CreateContext();

        int storedTrips = await verifyContext.Trips.CountAsync(TestContext.Current.CancellationToken);

        storedTrips.Should().Be(0);
    }
    #endregion

    #region FK_TripStop_Trip_TripId (ON DELETE CASCADE): deleting a trip deletes its stops, but not the city

    [Fact]
    public async Task DeleteAsync_WhenTripHasStops_DeletesItsStopsAndKeepsTheCityAndOtherStops()
    {
        // Arrange: a user that owns the trips
        int userId;
        await using (var userContext = _db.CreateContext())
        {
            SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(userContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
            RegisterHandler registerHandler = new RegisterHandler(_cities, userAccountRepository, passwordHasher, TimeProvider.System);

            userId = await registerHandler.RegisterAsync(new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = "Abc123!"
            });
        }

        // Arrange: two trips, each with Copenhagen as a stop
        int deletedTripId;
        await using (var tripContext = _db.CreateContext())
        {
            var tripRepository = new SqlTripRepository(tripContext);

            deletedTripId = await tripRepository.CreateTripForUserAsync(new CreateTripDTO { IsCompleted = false, Status = TripStatus.Planned }, userId);
            await tripRepository.AddCityToTripAsync(deletedTripId, new ImportedCityDTO
            {
                ExternalCityId = CopenhagenId,
                CityName = "Copenhagen",
                CountryCode = "DK",
                CountryName = "Denmark",
                ContinentName = "Europe"
            });

            int keptTripId = await tripRepository.CreateTripForUserAsync(new CreateTripDTO { IsCompleted = false, Status = TripStatus.Planned }, userId);
            await tripRepository.AddCityToTripAsync(keptTripId, new ImportedCityDTO
            {
                ExternalCityId = CopenhagenId,
                CityName = "Copenhagen",
                CountryCode = "DK",
                CountryName = "Denmark",
                ContinentName = "Europe"
            });
        }

        // Act: delete the first trip
        await using (var deleteContext = _db.CreateContext())
        {
            await new SqlTripRepository(deleteContext).DeleteAsync(deletedTripId);
        }

        // Assert: only the other trip's stop is left, and the city itself is still stored
        await using var connection = new SqlConnection(_db.ConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.TripStop", connection);
        int remainingStops = (int)(await command.ExecuteScalarAsync(TestContext.Current.CancellationToken))!;

        await using var verifyContext = _db.CreateContext();
        int storedCities = await verifyContext.Cities.CountAsync(city => city.ExternalCityId == CopenhagenId, TestContext.Current.CancellationToken);

        remainingStops.Should().Be(1);
        storedCities.Should().Be(1);
    }
    #endregion
}