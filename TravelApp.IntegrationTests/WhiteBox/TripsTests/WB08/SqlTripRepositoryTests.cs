using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.TripsTests.WB08;

/// <summary>
/// WB08-S1: Transaction rollback when adding a duplicate destination fails.
/// </summary>
[Collection("Database")]
public class SqlTripRepositoryTests : IAsyncLifetime
{
    private readonly DatabaseFixture _databaseFixture;

    public SqlTripRepositoryTests(DatabaseFixture databaseFixture)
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

    // Test case: WB08-S1
    // Test level: Narrow Database Integration Test
    // Why: Verificerer at hele transaktionen rulles tilbage, hvis en destination fejler efter oprettelsen af rejsen.
    [Fact]
    public async Task CreateTripForUserAndAddCitiesInATranscationAsync_WhenDuplicateDestinationFails_ShouldRollBackTransaction()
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

        // Create the user required for the test.
        await using (TravelDbContext userContext = _databaseFixture.CreateContext())
        {
            SqlUserAccountRepository accounts = new SqlUserAccountRepository(userContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();

            string passwordHash = passwordHasher.Hash("Abc123!");

            DateTime createdAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            NewAccount account = new NewAccount(
                FirstName: "Anna",
                LastName: "Hansen",
                Birthday: new DateOnly(1990, 1, 1),
                CreatedAt: createdAt,
                HomeCity: homeCity,
                UserName: "anna123",
                NormalizedUserName: "ANNA123",
                PasswordHash: passwordHash
            );

            User user = await accounts.CreateAsync(account);
            userId = user.Id;
        }

        // Prepare valid trip data.
        DateTime startDate = new DateTime(2027, 7, 1, 0, 0, 0, DateTimeKind.Unspecified);
        DateTime endDate = new DateTime(2027, 7, 6, 0, 0, 0, DateTimeKind.Unspecified);
        CreateTripDTO trip = new CreateTripDTO
        {
            StartDate = startDate,
            EndDate = endDate,
            PlanNotes = null,
            ExperienceNotes = null,
            IsCompleted = false,
            Status = TripStatus.Planned
        };

        // Prepare a destination that does not exist in the database.
        ImportedCityDTO destination = new ImportedCityDTO
        {
            ExternalCityId = 900005,
            CityName = "Rome",
            CountryCode = "IT",
            CountryName = "Italy",
            ContinentName = "Europe"
        };

        // Add the same destination twice to trigger a conflict.
        List<ImportedCityDTO> destinations = new List<ImportedCityDTO>
        {
            destination,
            destination
        };

        await using (TravelDbContext tripContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository tripRepository = new SqlTripRepository(tripContext);

            // Act
            Func<Task> act = () => tripRepository.CreateTripForUserAndAddCitiesInATranscationAsync(trip, userId, destinations);

            // Assert - verify that the duplicate destination causes a conflict.
            await act.Should().ThrowExactlyAsync<TravelAppConflictException>();
        }

        // Assert - verify the persisted database state after rollback.
        await using (TravelDbContext queryContext = _databaseFixture.CreateContext())
        {
            bool tripExists = await queryContext.Trips.AsNoTracking().AnyAsync(savedTrip => savedTrip.UserId == userId, TestContext.Current.CancellationToken);

            bool destinationExists = await queryContext.Cities.AsNoTracking().AnyAsync(city => city.ExternalCityId == destination.ExternalCityId, TestContext.Current.CancellationToken);

            tripExists.Should().BeFalse();
            destinationExists.Should().BeFalse();
        }
    }
}