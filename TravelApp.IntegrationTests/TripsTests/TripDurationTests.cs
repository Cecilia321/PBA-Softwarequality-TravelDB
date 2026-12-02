using FluentAssertions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Moq;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Handlers.Trips;
using TravelApp.BusinessLogic.Handlers.Trips.CreateTrip;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.TripTests;

[Collection("Database")]
public class TripDurationTests : IAsyncLifetime
{
    private const int CopenhagenId = 2618425;

    private readonly DatabaseFixture _db;
    private readonly GetExternalCityAndCountryHandler _cities;

    AspNetPasswordHasher _passwordHasher;

    public TripDurationTests(DatabaseFixture db)
    {
        _db = db;
        _passwordHasher = new AspNetPasswordHasher();

        // Only the external locations API is faked. Repository, hasher and database are real.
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


    #region Trip duration is calculated correctly

    [Fact]
    public async Task GetDetailsAsync_WhenTripExists_ReturnsCorrectDuration()
    {
        // Arrange
        // - Create a new user - Anna
        int userId;

        await using (var userContext = _db.CreateContext())
        {
            SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(userContext);

            RegisterHandler registerHandler = new RegisterHandler(
                _cities,
                userAccountRepository,
                _passwordHasher,
                TimeProvider.System);

            RegisterRequest newUser = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = "Abc123!"
            };

            userId = await registerHandler.RegisterAsync(newUser);
        }

        // - Create a trip lasting 30 days
        DateTime startDate = DateTime.Parse("2027-07-01");
        DateTime endDate = startDate.AddDays(30);

        int tripId;

        await using (var tripContext = _db.CreateContext())
        {
            SqlTripRepository tripRepository = new SqlTripRepository(tripContext);

            CreateTripDTO newTrip = new CreateTripDTO
            {
                StartDate = startDate,
                EndDate = endDate,
                IsCompleted = false,
                Status = TripStatus.Planned
            };

            tripId = await tripRepository.CreateTripForUserAsync(newTrip, userId);
        }

        // Act
        await using var queryContext = _db.CreateContext();

        SqlTripRepository repository = new SqlTripRepository(queryContext);

        TripDetailsDTO actualTrip = await repository.GetDetailsAsync(tripId);

        // Assert
        int actualDurationDays = TripRules.CountInclusiveDurationDays(actualTrip.StartDate, actualTrip.EndDate);
        actualDurationDays.Should().Be(31);
    }
    #endregion

    #region Missing trip dates return zero duration

    [Theory]
    [InlineData(null, "2027-07-31")]
    [InlineData("2027-07-01", null)]
    [InlineData(null, null)]
    public async Task GetDetailsAsync_NullDates_ReturnsDurationOf0(string startDate, string endDate)
    {
        // Arrange
        // - Create a new user - Anna
        int userId;

        await using (var userContext = _db.CreateContext())
        {
            SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(userContext);

            RegisterHandler registerHandler = new RegisterHandler(
                _cities,
                userAccountRepository,
                _passwordHasher,
                TimeProvider.System);

            RegisterRequest newUser = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = "Abc123!"
            };

            userId = await registerHandler.RegisterAsync(newUser);
        }

        int tripId;

        await using (var tripContext = _db.CreateContext())
        {
            SqlTripRepository tripRepository = new SqlTripRepository(tripContext);

            CreateTripDTO newTrip = new CreateTripDTO
            {
                StartDate = startDate is null
                    ? null
                    : DateTime.Parse(startDate),

                EndDate = endDate is null
                    ? null
                    : DateTime.Parse(endDate),
                IsCompleted = false,
                Status = TripStatus.Planned
            };

            tripId = await tripRepository.CreateTripForUserAsync(newTrip, userId);
        }

        // Act
        await using var queryContext = _db.CreateContext();

        SqlTripRepository repository = new SqlTripRepository(queryContext);

        TripDetailsDTO actualTrip = await repository.GetDetailsAsync(tripId);

        // Assert
        int actualDurationDays = TripRules.CountInclusiveDurationDays(actualTrip.StartDate, actualTrip.EndDate);
        actualDurationDays.Should().Be(0);
    }
    #endregion

    #region Invalid trip date range throws an exception

    [Fact]
    public async Task GetDetailsAsync_WrongOrderDates_ReturnsException()
    {
        // Arrange
        // - Create a new user - Anna
        int userId;

        await using (var userContext = _db.CreateContext())
        {
            SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(userContext);

            RegisterHandler registerHandler = new RegisterHandler(
                _cities,
                userAccountRepository,
                _passwordHasher,
                TimeProvider.System);

            RegisterRequest newUser = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = "Abc123!"
            };

            userId = await registerHandler.RegisterAsync(newUser);
        }

        // - Create a trip lasting 30 days
        DateTime startDate = DateTime.Parse("2027-07-31");
        DateTime endDate = DateTime.Parse("2027-07-01");

        int tripId;

        // Arrange
        await using var tripContext = _db.CreateContext();

        SqlTripRepository tripRepository = new SqlTripRepository(tripContext);

        CreateTripDTO newTrip = new CreateTripDTO
        {
            StartDate = startDate,
            EndDate = endDate,
            IsCompleted = false,
            Status = TripStatus.Planned
        };

        // Act
        Func<Task> act = async () => await tripRepository.CreateTripForUserAsync(newTrip, userId);

        // Assert
        var exception = await act.Should().ThrowAsync<DbUpdateException>();

        exception.WithInnerException<SqlException>().WithMessage("*CK_Trip_DateRange*");
    }
    #endregion
}