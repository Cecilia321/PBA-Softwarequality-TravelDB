using FluentAssertions;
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
namespace TravelApp.IntegrationTests.LocationsTests;

[Collection("Database")]
public class LocationConstraintTests : IAsyncLifetime
{
    private const int CopenhagenId = 2618425;
    private const int AarhusId = 2624652;

    private readonly DatabaseFixture _db;
    private readonly GetExternalCityAndCountryHandler _cities;

    public LocationConstraintTests(DatabaseFixture db)
    {
        _db = db;

        // Only the external locations API is faked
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

    #region UX_City_ExternalCityId: a city that is already stored is reused, not stored twice

    [Fact]
    public async Task AddCityToTripAsync_WhenCityIsAlreadyStored_ReusesTheStoredCity()
    {
        // Arrange: registering a user, stores Copenhagen (and Denmark, Europe)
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

        // Act: a trip adds the same city
        await using (var tripContext = _db.CreateContext())
        {
            var tripRepository = new SqlTripRepository(tripContext);

            int tripId = await tripRepository.CreateTripForUserAsync(new CreateTripDTO
            {
                IsCompleted = false,
                Status = TripStatus.Planned
            }, userId);

            await tripRepository.AddCityToTripAsync(tripId, new ImportedCityDTO
            {
                ExternalCityId = CopenhagenId,
                CityName = "Copenhagen",
                CountryCode = "DK",
                CountryName = "Denmark",
                ContinentName = "Europe"
            });
        }

        // Assert
        await using var verifyContext = _db.CreateContext();
        int storedCities = await verifyContext.Cities.CountAsync(city => city.ExternalCityId == CopenhagenId, TestContext.Current.CancellationToken);

        storedCities.Should().Be(1);
    }

    // UX_Country_Alpha2Code: two cities in the same country share one country row
    [Fact]
    public async Task AddCityToTripAsync_WhenCountryIsAlreadyStored_ReusesTheStoredCountry()
    {
        // Arrange: registering a user stores Copenhagen and Denmark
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

        // Act: a trip adds another Danish city
        await using (var tripContext = _db.CreateContext())
        {
            var tripRepository = new SqlTripRepository(tripContext);

            int tripId = await tripRepository.CreateTripForUserAsync(new CreateTripDTO
            {
                IsCompleted = false,
                Status = TripStatus.Planned
            }, userId);

            await tripRepository.AddCityToTripAsync(tripId, new ImportedCityDTO
            {
                ExternalCityId = AarhusId,
                CityName = "Aarhus",
                CountryCode = "DK",
                CountryName = "Denmark",
                ContinentName = "Europe"
            });
        }

        // Assert: two cities, but still one Denmark
        await using var verifyContext = _db.CreateContext();
        int storedCities = await verifyContext.Cities.CountAsync(TestContext.Current.CancellationToken);
        int storedCountries = await verifyContext.Countries.CountAsync(
            country => country.Alpha2Code == "DK",
            TestContext.Current.CancellationToken);

        storedCities.Should().Be(2);
        storedCountries.Should().Be(1);
    }
    #endregion
}