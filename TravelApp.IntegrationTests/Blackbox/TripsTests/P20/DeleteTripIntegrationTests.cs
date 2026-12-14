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

/// <summary>
/// P20-T01 (Narrow Integration Test)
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

        var locations = new Mock<IExternalLocationsClient>();
        locations
            .Setup(client => client.GetCityByIdAsync(copenhagenId))
            .ReturnsAsync(new ExternalCityDTO
            {
                ExternalCityId = copenhagenId,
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

        var cities = new GetExternalCityAndCountryHandler(locations.Object);

        int userId;
        await using (var userContext = _databaseFixture.CreateContext())
        {
            var registerHandler = new RegisterHandler(
                cities,
                new SqlUserAccountRepository(userContext),
                new AspNetPasswordHasher(),
                clock);

            userId = await registerHandler.RegisterAsync(new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = copenhagenId,
                Password = "Abc123!"
            });
        }

        int tripId;
        await using (var tripContext = _databaseFixture.CreateContext())
        {
            var repository = new SqlTripRepository(tripContext);

            tripId = await repository.CreateTripForUserAsync(new CreateTripDTO
            {
                StartDate = new DateTime(2027, 7, 1, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2027, 7, 31, 0, 0, 0, DateTimeKind.Unspecified),
                IsCompleted = false,
                Status = TripStatus.Planned
            }, userId);
        }

        var currentUser = new Mock<ICurrentUser>();
        currentUser.Setup(user => user.UserId).Returns(userId);

        // Act
        await using (var deleteContext = _databaseFixture.CreateContext())
        {
            var repository = new SqlTripRepository(deleteContext);
            var handler = new DeleteTripHandler(repository, currentUser.Object);

            await handler.DeleteTripAsync(tripId);
        }

        // Assert
        await using var verifyContext = _databaseFixture.CreateContext();
        var verifyRepository = new SqlTripRepository(verifyContext);
        var actualTrip = await verifyRepository.GetDetailsAsync(tripId);

        actualTrip.Should().BeNull();
    }
}