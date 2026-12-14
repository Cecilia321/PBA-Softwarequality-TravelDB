using FluentAssertions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.Blackbox.TripsTests.P17;

// P17-T01 - Create a trip with an existing owner.
// P17-T03 - Reject trip creation with a non-existing owner.
// Black-box Testing - Equivalence Partitioning.
// Narrow Integration Testing - Database integration.
// Real repositories and SQL Server database.
// No test doubles.
// Verifies the relationship between a trip and its owner,
// including enforcement of the foreign key constraint.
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

    // Test case: P17-T01
    // Test level: Narrow Integration Test
    // Why: Vi gemmer rejsen i en rigtig database og læser UserId tilbage, så relationen til brugeren bliver prøvet.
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


    
    // Test case: P17-T03
    // Test level: Narrow Integration Test
    // Why: En ukendt bruger skal afvises af foreign key-constraintet. Det kan kun ses med en rigtig database.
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
