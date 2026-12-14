using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using Moq;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;
using TravelApp.BusinessLogic.Handlers.ExternalLocations.GetExternalCityAndCountry;
using TravelApp.BusinessLogic.Handlers.Trips.DeleteTrip;
using TravelApp.BusinessLogic.Interfaces.ExternalApiInterfaces;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.Blackbox.TripsTests.P20;

// P20-T01 - Delete a trip owned by the current user.
// Black-box Testing - Equivalence Partitioning.
// Narrow Integration Testing - Database integration.
// Real handler, repositories and SQL Server database.
// Current user and External Locations API are stubbed.
// FakeTimeProvider replaces the system clock during registration.
// State-based verification of trip deletion.

/// <summary>
/// P20-T01
/// P20-T02 (Postman)
/// P20-T03 (Postman)
/// </summary>
[Collection("Database")]
public class DeleteTripIntegrationTests : IAsyncLifetime
{
    private readonly DatabaseFixture _databaseFixture;

    public DeleteTripIntegrationTests(DatabaseFixture databaseFixture)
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

    // Test case: P20-T01
    // Test level: Narrow Integration Test
    // Why: Vi slår rejsen op i SQL Server efter sletning for at kontrollere, at den er væk.
    // ICurrentUser er en stub for den indloggede ejer.
    [Fact]
    public async Task DeleteTripAsync_WhenUserOwnsTrip_ShouldDeleteTrip()
    {
        // Arrange
        const int copenhagenId = 2618425;

        var clock = new FakeTimeProvider(
            new DateTimeOffset(2026, 12, 3, 0, 0, 0, TimeSpan.Zero));

        ExternalCityDTO city = new ExternalCityDTO
        {
            ExternalCityId = copenhagenId,
            Name = "Copenhagen",
            CountryCode = "DK"
        };

        ExternalCountryDTO country = new ExternalCountryDTO
        {
            Alpha2Code = "DK",
            Name = "Denmark",
            Region = "Europe",
            Subregion = "Northern Europe"
        };

        // Stub returns predefined city and country data.
        var locationsStub = new Mock<IExternalLocationsClient>();

        locationsStub
            .Setup(client => client.GetCityByIdAsync(copenhagenId))
            .ReturnsAsync(city);

        locationsStub
            .Setup(client => client.GetCountryByCodeAsync("DK"))
            .ReturnsAsync(country);

        var cities = new GetExternalCityAndCountryHandler(locationsStub.Object);

        // Create the user who will own the trip.
        int userId;

        await using (var userContext = _databaseFixture.CreateContext())
        {
            var repository = new SqlUserAccountRepository(userContext);
            var passwordHasher = new AspNetPasswordHasher();

            var registerHandler = new RegisterHandler(cities, repository, passwordHasher, clock);

            RegisterRequest request = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = copenhagenId,
                Password = "Abc123!"
            };

            userId = await registerHandler.RegisterAsync(request);
        }

        // Create a trip owned by the registered user.
        int tripId;

        await using (var tripContext = _databaseFixture.CreateContext())
        {
            var repository = new SqlTripRepository(tripContext);

            CreateTripDTO trip = new CreateTripDTO
            {
                StartDate = new DateTime(2027, 7, 1),
                EndDate = new DateTime(2027, 7, 31),
                IsCompleted = false,
                Status = TripStatus.Planned
            };

            tripId = await repository.CreateTripForUserAsync(trip, userId);
        }

        // Stub simulates the authenticated owner of the trip.
        var currentUserStub = new Mock<ICurrentUser>();

        currentUserStub
            .Setup(user => user.UserId)
            .Returns(userId);

        // Act
        await using (var deleteContext = _databaseFixture.CreateContext())
        {
            var repository = new SqlTripRepository(deleteContext);
            var handler = new DeleteTripHandler(repository, currentUserStub.Object);

            await handler.DeleteTripAsync(tripId);
        }

        // Assert - verify that the deleted trip can no longer be retrieved.
        await using var verifyContext = _databaseFixture.CreateContext();

        var verifyRepository = new SqlTripRepository(verifyContext);
        var actualTrip = await verifyRepository.GetDetailsAsync(tripId);

        actualTrip.Should().BeNull();
    }
}