using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using Moq;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Handlers.ExternalLocations.GetExternalCityAndCountry;
using TravelApp.BusinessLogic.Handlers.Trips.TripCity;
using TravelApp.BusinessLogic.Handlers.Trips.UpdateTrip;
using TravelApp.BusinessLogic.Interfaces.ExternalApiInterfaces;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.Blackbox.TripsTests.P19;

// P19-T01 - Update and persist trip planning notes.
// P19-T02 - Remove the last destination from a trip.
// Black-box Testing - Equivalence Partitioning.
// Narrow Integration Testing - Database integration.
// Real handlers, repositories and SQL Server database.
// Current user is stubbed.
// FakeTimeProvider replaces the system clock in P19-T01.
// External Locations API is replaced by a test double in P19-T02.
// State-based verification of persisted trip changes.

/// <summary>
/// P19-T01 
/// P19-T02
/// P19-T03 (Unit Test)
/// P19-T04 (Unit Test)
/// P19-T05 (Unit Test)
/// P19-T06 (Unit Test og Postman)
/// </summary>
[Collection("Database")]
public class UpdateTripIntegrationTests : IAsyncLifetime
{
    private readonly DatabaseFixture _databaseFixture;

    public UpdateTripIntegrationTests(DatabaseFixture databaseFixture)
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

    // Test case: P19-T01
    // Test level: Narrow Integration Test
    // Why: Vi genlæser rejsen fra SQL Server for at kontrollere, at de nye noter
    // er gemt. ICurrentUser er en stub for den indloggede ejer.
    [Fact]
    public async Task UpdateTripAsync_WhenOwnerChangesPlanNotes_ShouldStoreNewNotes()
    {
        // Arrange
        const string expectedPlanNotes = "Besøg Nationalmuseet";

        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 3, 0, 0, 0, TimeSpan.Zero));

        var homeCity = new ImportedCityDTO
        {
            ExternalCityId = 2618425,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        int tripId;
        var currentUser = new Mock<ICurrentUser>();

        await using (TravelDbContext setupContext = _databaseFixture.CreateContext())
        {
            var accounts = new SqlUserAccountRepository(setupContext);
            var passwordHasher = new AspNetPasswordHasher();

            User owner = await accounts.CreateAsync(new NewAccount(
                FirstName: "Anna",
                LastName: "Hansen",
                Birthday: new DateOnly(1990, 1, 1),
                CreatedAt: clock.GetUtcNow().UtcDateTime,
                HomeCity: homeCity,
                UserName: "anna123",
                NormalizedUserName: "ANNA123",
                PasswordHash: passwordHasher.Hash("Abc123!")));

            currentUser.Setup(user => user.UserId).Returns(owner.Id);
            currentUser.Setup(user => user.IsAdmin).Returns(false);

            var trips = new SqlTripRepository(setupContext);

            CreateTripDTO trip = new CreateTripDTO
            {
                Status = TripStatus.Planned,
                IsCompleted = false,
                StartDate = new DateTime(2027, 7, 1, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2027, 7, 6, 0, 0, 0, DateTimeKind.Unspecified),
                PlanNotes = "Besøg Tivoli"
            };

            tripId = await trips.CreateTripForUserAsync(trip, owner.Id);
        }

        var request = new UpdateTripRequest
        {
            PlanNotes = expectedPlanNotes
        };

        await using TravelDbContext updateContext = _databaseFixture.CreateContext();
        var updateRepository = new SqlTripRepository(updateContext);
        var handler = new UpdateTripHandler(updateRepository, currentUser.Object, clock);

        // Act
        await handler.UpdateTripAsync(tripId, request);

        // Genlæs rejsen fra SQL Server med en ny kontekst.
        await using TravelDbContext verifyContext = _databaseFixture.CreateContext();
        var verifyRepository = new SqlTripRepository(verifyContext);
        TripDetailsDTO? savedTrip = await verifyRepository.GetDetailsAsync(tripId);
        string? actualPlanNotes = savedTrip?.PlanNotes;

        // Assert
        actualPlanNotes.Should().Be(expectedPlanNotes);
    }

    // Test case: P19-T02
    // Test level: Narrow Integration Test
    // Why: Vi genlæser rejsen fra SQL Server for at kontrollere, at den stadig
    // findes med nul destinationer. ICurrentUser er en stub for den indloggede ejer.
    [Fact]
    public async Task RemoveCityAsync_WhenOwnerRemovesLastCity_ShouldStoreTripWithoutDestinations()
    {
        // Arrange
        var homeCity = new ImportedCityDTO
        {
            ExternalCityId = 2618425,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        var destination = new ImportedCityDTO
        {
            ExternalCityId = 3169070,
            CityName = "Rome",
            CountryCode = "IT",
            CountryName = "Italy",
            ContinentName = "Europe"
        };

        int tripId;
        int cityId;
        var currentUser = new Mock<ICurrentUser>();

        await using (TravelDbContext setupContext = _databaseFixture.CreateContext())
        {
            var accounts = new SqlUserAccountRepository(setupContext);
            var passwordHasher = new AspNetPasswordHasher();

            User owner = await accounts.CreateAsync(new NewAccount(
                FirstName: "Anna",
                LastName: "Hansen",
                Birthday: new DateOnly(1990, 1, 1),
                CreatedAt: new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc),
                HomeCity: homeCity,
                UserName: "anna123",
                NormalizedUserName: "ANNA123",
                PasswordHash: passwordHasher.Hash("Abc123!")));

            currentUser.Setup(user => user.UserId).Returns(owner.Id);
            currentUser.Setup(user => user.IsAdmin).Returns(false);

            var trips = new SqlTripRepository(setupContext);
            var trip = new CreateTripDTO
            {
                Status = TripStatus.Planned,
                IsCompleted = false,
                StartDate = new DateTime(2027, 7, 1, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2027, 7, 6, 0, 0, 0, DateTimeKind.Unspecified)
            };

            tripId = await trips.CreateTripForUserAndAddCitiesInATranscationAsync(trip, owner.Id, [destination]);

            TripDetailsDTO tripBeforeRemoval = await trips.GetDetailsAsync(tripId) ?? throw new InvalidOperationException("Testrejsen blev ikke fundet.");

            cityId = tripBeforeRemoval.Cities.Single().Id;
        }

        var locations = new Mock<IExternalLocationsClient>();
        var cities = new GetExternalCityAndCountryHandler(locations.Object);

        await using TravelDbContext updateContext = _databaseFixture.CreateContext();
        var updateRepository = new SqlTripRepository(updateContext);
        var handler = new TripCityHandler(updateRepository, currentUser.Object, cities);

        // Act
        await handler.RemoveCityAsync(tripId, cityId);

        // Genlæs rejsen fra SQL Server med en ny kontekst.
        await using TravelDbContext verifyContext = _databaseFixture.CreateContext();
        var verifyRepository = new SqlTripRepository(verifyContext);
        TripDetailsDTO? savedTrip = await verifyRepository.GetDetailsAsync(tripId);
        List<TripDestinationDTO>? actualDestinations = savedTrip?.Cities;

        // Assert
        actualDestinations.Should().BeEmpty();
    }
}