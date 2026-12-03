using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Moq;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.DTOs.Users;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Handlers.Trips.CreateTrip;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.TripsTests;

/// <summary>Black-box database tests for P18-T01 (oprettelse af rejse, FR-13, FR-15–FR-18).</summary>
[Collection("Database")]
public class CreateTripRepositoryTests : IAsyncLifetime
{
    private const int _copenhagenExternalCityId = 2618425; // Copenhagen Countries.Dev Id from https://countries.dev/place/2618425

    private readonly DatabaseFixture _databaseFixture;
    private readonly GetExternalCityAndCountryHandler _cities;
    private readonly FakeTimeProvider _clock;

    public CreateTripRepositoryTests(DatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;

        int clockYear = 2026;
        int clockMonth = 12;
        int clockDay = 3;
        DateTimeOffset clockTime = new DateTimeOffset(clockYear, clockMonth, clockDay, 0, 0, 0, TimeSpan.Zero);
        _clock = new FakeTimeProvider(clockTime);

        ExternalCityDTO copenhagen = new ExternalCityDTO
        {
            ExternalCityId = _copenhagenExternalCityId,
            Name = "Copenhagen",
            CountryCode = "DK"
        };

        ExternalCountryDTO denmark = new ExternalCountryDTO
        {
            Alpha2Code = "DK",
            Name = "Denmark",
            Region = "Europe",
            Subregion = "Northern Europe"
        };

        Mock<IExternalLocationsClient> externalLocationsClient = new Mock<IExternalLocationsClient>();
        externalLocationsClient.Setup(client => client.GetCityByIdAsync(_copenhagenExternalCityId)).ReturnsAsync(copenhagen);
        externalLocationsClient.Setup(client => client.GetCountryByCodeAsync("DK")).ReturnsAsync(denmark);

        _cities = new GetExternalCityAndCountryHandler(externalLocationsClient.Object);
    }

    public async ValueTask InitializeAsync()
    {
        await _databaseFixture.ResetAsync();
    }

    public ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }

    // P18-T01: gyldig ejer, datoer, destinationer og noter. Rejsen oprettes.
    [Fact]
    public async Task CreateTripAsync_WhenOwnerDatesDestinationsAndNotesAreValid_ShouldSaveThatTrip()
    {
        // Arrange the test data
        // - Create a new user - Anna
        int userId;
        await using (TravelDbContext userContext = _databaseFixture.CreateContext())
        {
            SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(userContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
            RegisterHandler registerHandler = new RegisterHandler(_cities, userAccountRepository, passwordHasher, _clock);

            int birthdayYear = 1990;
            int birthdayMonth = 1;
            int birthdayDay = 1;
            DateOnly birthday = new DateOnly(birthdayYear, birthdayMonth, birthdayDay);

            RegisterRequest newUser = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Korikova",
                Birthday = birthday,
                UserName = "anna123",
                ExternalCityId = _copenhagenExternalCityId,
                Password = "Abc123!"
            };

            userId = await registerHandler.RegisterAsync(newUser);
        }

        // - Create Anna's trip with a valid owner, dates, one destination and both notes
        int startYear = 2027;
        int startMonth = 7;
        int startDay = 1;
        DateTime startDate = new DateTime(startYear, startMonth, startDay);

        int endYear = 2027;
        int endMonth = 7;
        int endDay = 6;
        DateTime endDate = new DateTime(endYear, endMonth, endDay);

        int tripId;
        await using (TravelDbContext createTripContext = _databaseFixture.CreateContext())
        {
            SqlUserRepository users = new SqlUserRepository(createTripContext);
            SqlTripRepository trips = new SqlTripRepository(createTripContext);
            Mock<ICurrentUser> currentUser = new Mock<ICurrentUser>();
            currentUser.Setup(user => user.UserId).Returns(userId);

            CreateTripHandler handler = new CreateTripHandler(users, trips, currentUser.Object, _cities, _clock);

            CreateTripRequest request = new CreateTripRequest
            {
                Status = TripStatus.Planned,
                StartDate = startDate,
                EndDate = endDate,
                PlanNotes = "Besøg Tivoli",
                ExperienceNotes = "God mad",
                ExternalCityIds = new List<int> { _copenhagenExternalCityId }
            };

            CreateTripDTO createdTrip = await handler.CreateTripAsync(request);
            tripId = createdTrip.Id;
        }

        // Arrange the expected
        // -- Arrange the expected city id
        int expectedCityId; //  Burde være ID 21 med væres nuværende test data.
        await using (TravelDbContext cityContext = _databaseFixture.CreateContext())
        {
            // We call the database because SQL generates the id for the city.
            City copenhagen = await cityContext.Cities.FirstAsync(city => city.ExternalCityId == _copenhagenExternalCityId, TestContext.Current.CancellationToken);
            expectedCityId = copenhagen.Id;
        }

        // -- Arrange the expected destination
        TripDestinationDTO expectedDestination = new TripDestinationDTO
        {
            Id = expectedCityId,
            City = "Copenhagen",
            Country = "Denmark",
            Continent = "Europe"
        };

        List<TripDestinationDTO> expectedDestinations = new List<TripDestinationDTO>();
        expectedDestinations.Add(expectedDestination);

        // -- Arrange the expected trip
        TripDetailsDTO expectedTrip = new TripDetailsDTO
        {
            Id = tripId,
            StartDate = startDate,
            EndDate = endDate,
            IsCompleted = false,
            Status = TripStatus.Planned,
            PlanNotes = "Besøg Tivoli",
            ExperienceNotes = "God mad",
            Cities = expectedDestinations
        };

        // Act
        // - Read the saved trip back from the database
        int? actualSavedOwnerId;
        TripDetailsDTO? actualSavedTrip;
        await using (TravelDbContext queryContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository tripsRepository = new SqlTripRepository(queryContext);

            actualSavedOwnerId = await tripsRepository.GetTripOwnerIdAsync(tripId);
            actualSavedTrip = await tripsRepository.GetDetailsAsync(tripId);
        }

        // Assert
        actualSavedOwnerId.Should().Be(userId);
        actualSavedTrip.Should().BeEquivalentTo(expectedTrip);
    }
}
