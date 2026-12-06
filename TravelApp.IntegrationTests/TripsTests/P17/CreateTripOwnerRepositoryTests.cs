using FluentAssertions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.SQLRepositories;

// Black-box database integration tests for P17 (FR-15).
// P17-T01: A trip must belong to an existing user.
// P17-T02: A trip without an owner must be rejected.
// P17-T03: A trip with an unknown owner must be rejected.
namespace TravelApp.IntegrationTests.TripsTests.P17;

/// <summary>Black-box database tests for P17 (en rejse skal være tilknyttet en bruger, FR-15).</summary>
[Collection("Database")]
public class CreateTripOwnerRepositoryTests : IAsyncLifetime
{
    private readonly DatabaseFixture _databaseFixture;

    public CreateTripOwnerRepositoryTests(DatabaseFixture databaseFixture)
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

    // P17-T01: eksisterende bruger. Rejsen knyttes til brugeren.
    [Fact]
    public async Task CreateTripForUserAsync_WhenUserExists_ShouldSaveTripWithCorrectOwner()
    {
        // Arrange
        // - Create a new user - Anna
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
            SqlUserAccountRepository accounts =  new SqlUserAccountRepository(userContext);

            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();

            NewAccount account = new NewAccount(
                FirstName: "Anna",
                LastName: "Hansen",
                Birthday: new DateOnly(1990, 1, 1),
                CreatedAt: new DateTime(2026, 1, 1),
                HomeCity: homeCity,
                UserName: "anna123",
                NormalizedUserName: "ANNA123",
                PasswordHash: passwordHasher.Hash("Abc123!")
            );

            User user = await accounts.CreateAsync(account);
            userId = user.Id;
        }

        // Prepare valid trip data.
        CreateTripDTO trip = new CreateTripDTO
        {
            StartDate = new DateTime(2027, 1, 10),
            EndDate = new DateTime(2027, 1, 15),
            PlanNotes = null,
            ExperienceNotes = null,
            IsCompleted = false,
            Status = TripStatus.Planned
        };

        int tripId;

        await using (TravelDbContext tripContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository tripRepository = new SqlTripRepository(tripContext);

            // Act
            tripId = await tripRepository.CreateTripForUserAsync(trip, userId);
        }

        // Assert - retrieve the persisted trip using a new context.
        await using TravelDbContext queryContext =  _databaseFixture.CreateContext();

        Trip savedTrip = await queryContext.Trips
            .AsNoTracking().SingleAsync(TestContext.Current.CancellationToken);

        // Verify that the trip belongs to the correct user.
        tripId.Should().BeGreaterThan(0);
        savedTrip.Id.Should().Be(tripId);
        savedTrip.UserId.Should().Be(userId);
    }


    
    // P17-T02 - FR-15
    // The database must reject a trip without an owner.
    [Fact]
    public async Task InsertTrip_WhenOwnerIsNull_ShouldRejectTrip()
    {
        // Arrange
        const string sql = """
            INSERT INTO dbo.Trip
                (User_Id, IsCompleted, TripStatus)
            VALUES
                (NULL, 0, 0);
            """;

        await using (TravelDbContext tripContext = _databaseFixture.CreateContext())
        {
            // Act
            Func<Task> act = () => tripContext.Database.ExecuteSqlRawAsync(sql, TestContext.Current.CancellationToken);

            // Assert - verify the NOT NULL violation.
            SqlException exception = (await act.Should().ThrowExactlyAsync<SqlException>()).Which;

            exception.Number.Should().Be(515);
            exception.Message.Should().Contain("User_Id");
        }
        // Verify that no trip was stored.
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();

        int storedTrips = await queryContext.Trips.CountAsync(TestContext.Current.CancellationToken);
        storedTrips.Should().Be(0);
    }

    // P17-T03 - FR-15
    // The database must reject a trip with an unknown owner.
    [Fact]
    public async Task CreateTripForUserAsync_WhenUserDoesNotExist_ShouldRejectTrip()
    {
        // Arrange
        const int unknownUserId = 999;

        CreateTripDTO trip = new CreateTripDTO
        {
            StartDate = new DateTime(2027, 1, 10),
            EndDate = new DateTime(2027, 1, 15),
            PlanNotes = null,
            ExperienceNotes = null,
            IsCompleted = false,
            Status = TripStatus.Planned
        };

        await using (TravelDbContext tripContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository tripRepository = new SqlTripRepository(tripContext);

            // Act
            Func<Task> act = () => tripRepository.CreateTripForUserAsync(trip, unknownUserId);

            // Assert - verify the foreign key violation.
            DbUpdateException exception = (await act.Should().ThrowAsync<DbUpdateException>()).Which;

            SqlException sqlException = exception.InnerException.Should().BeOfType<SqlException>().Subject;
            sqlException.Number.Should().Be(547);
            sqlException.Message.Should().Contain("FK_Trip_User_UserId");
        }

        // Verify that no trip was stored.
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();

        int storedTrips = await queryContext.Trips.CountAsync(TestContext.Current.CancellationToken);
        storedTrips.Should().Be(0);
    }
}
