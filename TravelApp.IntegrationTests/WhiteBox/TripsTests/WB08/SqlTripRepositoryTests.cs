using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.WhiteBox.TripsTests.WB08;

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

    // Test case: ......... WB08-S1
    // Test level: ........ Narrow Database Integration Test
    // Layer: ............. DataAccess
    // Testing Approach: .. Classical-inspireret
    // Verification: ...... Output-based, State-based
    // Test Doubles: ...... Ingen
    // Real Dependencies: . Repository, DbContext, SQL Server, PasswordHasher
    // Why: ............... Hele databasetransaktionen skal rulles tilbage, hvis tilføjelse af en destination fejler efter oprettelsen af rejsen.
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

        Exception? actualException;

        // Act
        await using (TravelDbContext tripContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository tripRepository = new SqlTripRepository(tripContext);

            // Record.ExceptionAsync() opsamler exception, så testen kan fortsætte til Assert uden try/catch.
            actualException = await Record.ExceptionAsync(() =>
                tripRepository.CreateTripForUserAndAddCitiesInATranscationAsync(trip, userId, destinations));
        }

        // Read the persisted database state after the transaction.
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();

        bool tripExists = await queryContext.Trips.AsNoTracking().AnyAsync(savedTrip => savedTrip.UserId == userId, TestContext.Current.CancellationToken);

        bool destinationExists = await queryContext.Cities.AsNoTracking().AnyAsync(city => city.ExternalCityId == destination.ExternalCityId, TestContext.Current.CancellationToken);

        // Assert
        actualException.Should().BeOfType<TravelAppConflictException>();
        tripExists.Should().BeFalse();
        destinationExists.Should().BeFalse();
    }
}