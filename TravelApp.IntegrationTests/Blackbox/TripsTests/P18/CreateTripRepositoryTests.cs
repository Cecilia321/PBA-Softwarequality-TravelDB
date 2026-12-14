using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Moq;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Handlers.ExternalLocations.GetExternalCityAndCountry;
using TravelApp.BusinessLogic.Handlers.Trips.CreateTrip;
using TravelApp.BusinessLogic.Interfaces.ExternalApiInterfaces;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.Blackbox.TripsTests.P18;

/// <summary>
/// P18-T01
/// P18-T02
/// P18-T03 (Postman)
/// P18-T04 (Postman)
/// P18-T05 (Postman)
/// P18-T06 (Postman)
/// </summary>
[Collection("Database")]
public class CreateTripIntegrationTests : IAsyncLifetime
{
    private const int CopenhagenId = 2618425;
    private const int RomeId = 900005;

    private readonly DatabaseFixture _databaseFixture;
    private readonly GetExternalCityAndCountryHandler _cities;
    private readonly FakeTimeProvider _clock;

    public CreateTripIntegrationTests(DatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;

        // Use a fixed clock to make date validation deterministic.
        DateTimeOffset fixedTime = new DateTimeOffset(2026, 12, 3, 0, 0, 0, TimeSpan.Zero);
        _clock = new FakeTimeProvider(fixedTime);

        // Arrange external destination data.
        ExternalCityDTO rome = new ExternalCityDTO
        {
            ExternalCityId = RomeId,
            Name = "Rome",
            CountryCode = "IT"
        };

        ExternalCountryDTO italy = new ExternalCountryDTO
        {
            Alpha2Code = "IT",
            Name = "Italy",
            Region = "Europe",
            Subregion = "Southern Europe"
        };

        // Replace the external locations API with a test double.
        Mock<IExternalLocationsClient> externalLocationsClient = new Mock<IExternalLocationsClient>();

            externalLocationsClient
                .Setup(client => client.GetCityByIdAsync(RomeId))
                .ReturnsAsync(rome);

            externalLocationsClient
                .Setup(client => client.GetCountryByCodeAsync("IT"))
                .ReturnsAsync(italy);

        // Use the real external location handler.
        _cities = new GetExternalCityAndCountryHandler(externalLocationsClient.Object);
    }

    // Reset the database before each test.
    public async ValueTask InitializeAsync()
    {
        await _databaseFixture.ResetAsync();
    }

    public ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }


    // Test case: P18-T01
    // Test level: Narrow Integration Test
    // Why: Rejsen, noterne og destinationen skal ligge i databasen. ICurrentUser og IExternalLocationsClient er Stubs, fordi sessionen og kataloget ikke er det, testen skal bevise. Tilgangen er Classical.
    [Fact]
    public async Task CreateTripAsync_WhenTripDataIsValid_ShouldStoreTripWithDestinations()
    {
        // Arrange
        int userId;

        ImportedCityDTO homeCity = new ImportedCityDTO
        {
            ExternalCityId = CopenhagenId,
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

        // Prepare the trip destinations.
        List<int> destinationIds = new List<int>
        {
            RomeId
        };

        // Prepare valid trip data.
        CreateTripRequest request = new CreateTripRequest
        {
            Status = TripStatus.Planned,
            StartDate = new DateTime(2027, 7, 1),
            EndDate = new DateTime(2027, 7, 6),
            PlanNotes = "Visit the Colosseum",
            ExperienceNotes = "Great food",
            ExternalCityIds = destinationIds
        };

        // Simulate the authenticated user.
        Mock<ICurrentUser> currentUser = new Mock<ICurrentUser>();

        currentUser.Setup(user => user.UserId).Returns(userId);
        currentUser.Setup(user => user.IsAdmin).Returns(false);

        CreateTripDTO createdTrip;

        await using (TravelDbContext tripContext = _databaseFixture.CreateContext())
        {
            SqlUserRepository users = new SqlUserRepository(tripContext);
            SqlTripRepository trips = new SqlTripRepository(tripContext);

            CreateTripHandler handler = new CreateTripHandler(users, trips, currentUser.Object, _cities, _clock);

            // Act
            createdTrip = await handler.CreateTripAsync(request);
        }

        // Assert - retrieve the persisted trip using a new context.
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();

        Trip savedTrip = await queryContext.Trips.AsNoTracking()
            .Include(trip => trip.Cities)
            .ThenInclude(city => city.Country)
            .ThenInclude(country => country.Continent)
            .SingleAsync(TestContext.Current.CancellationToken);

        // Verify the trip identity and owner.
        createdTrip.Id.Should().BeGreaterThan(0);
        savedTrip.Id.Should().Be(createdTrip.Id);
        savedTrip.UserId.Should().Be(userId);

        // Verify the stored trip information.
        savedTrip.StartDate.Should().Be(new DateTime(2027, 7, 1));
        savedTrip.EndDate.Should().Be(new DateTime(2027, 7, 6));
        savedTrip.Status.Should().Be(TripStatus.Planned);
        savedTrip.IsCompleted.Should().BeFalse();
        savedTrip.PlanNotes.Should().Be("Visit the Colosseum");
        savedTrip.ExperienceNotes.Should().Be("Great food");

        // Verify that exactly one destination was stored.
        City savedDestination = savedTrip.Cities.Should().ContainSingle().Which;

        // Verify the destination and its geographical relationships.
        savedDestination.ExternalCityId.Should().Be(RomeId);
        savedDestination.Name.Should().Be("Rome");
        savedDestination.Country.Name.Should().Be("Italy");
        savedDestination.Country.Alpha2Code.Should().Be("IT");
        savedDestination.Country.Continent.Name.Should().Be("Europe");
    }


    // Test case: P18-T02
    // Test level: Narrow Integration Test
    // Why: En rejse med 0 destinationer skal stadig gemmes i databasen. ICurrentUser og IExternalLocationsClient er Stubs. Tilgangen er Classical.
    [Fact]
    public async Task CreateTripAsync_WhenTripHasNoDestinations_ShouldStoreTripWithoutDestinations()
    {
        // Arrange
        int userId;

        ImportedCityDTO homeCity = new ImportedCityDTO
        {
            ExternalCityId = CopenhagenId,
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

        // Prepare an empty list of destinations.
        List<int> destinationIds = new List<int>();

        // Prepare valid trip data without destinations.
        CreateTripRequest request = new CreateTripRequest
        {
            Status = TripStatus.Planned,
            StartDate = new DateTime(2027, 7, 1),
            EndDate = new DateTime(2027, 7, 6),
            PlanNotes = "Visit the Colosseum",
            ExperienceNotes = "Great food",
            ExternalCityIds = destinationIds
        };

        // Simulate the authenticated user.
        Mock<ICurrentUser> currentUser = new Mock<ICurrentUser>();
        currentUser.Setup(user => user.UserId).Returns(userId);
        currentUser.Setup(user => user.IsAdmin).Returns(false);

        CreateTripDTO createdTrip;

        await using (TravelDbContext tripContext = _databaseFixture.CreateContext())
        {
            SqlUserRepository users = new SqlUserRepository(tripContext);

            SqlTripRepository trips = new SqlTripRepository(tripContext);

            CreateTripHandler handler = new CreateTripHandler(users, trips, currentUser.Object, _cities, _clock);

            // Act
            createdTrip = await handler.CreateTripAsync(request);
        }

        // Assert - retrieve the persisted trip using a new context.
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();

        Trip savedTrip = await queryContext.Trips
            .AsNoTracking()
            .Include(trip => trip.Cities)
            .SingleAsync(TestContext.Current.CancellationToken);

        // Verify the trip identity and owner.
        createdTrip.Id.Should().BeGreaterThan(0);
        savedTrip.Id.Should().Be(createdTrip.Id);
        savedTrip.UserId.Should().Be(userId);

        // Verify the stored trip information.
        savedTrip.StartDate.Should().Be(new DateTime(2027, 7, 1));
        savedTrip.EndDate.Should().Be(new DateTime(2027, 7, 6));
        savedTrip.Status.Should().Be(TripStatus.Planned);
        savedTrip.IsCompleted.Should().BeFalse();
        savedTrip.PlanNotes.Should().Be("Visit the Colosseum");
        savedTrip.ExperienceNotes.Should().Be("Great food");

        // Verify that no destinations were added to the trip.
        savedTrip.Cities.Should().BeEmpty();
    }
}