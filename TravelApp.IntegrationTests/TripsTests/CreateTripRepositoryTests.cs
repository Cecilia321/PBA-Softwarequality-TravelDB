using FluentAssertions;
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
    private const int CopenhagenId = 2618425; // Copenhagen Countries.Dev Id from https://countries.dev/place/2618425

    private readonly DatabaseFixture _databaseFixture;
    private readonly GetExternalCityAndCountryHandler _cities;

    public CreateTripRepositoryTests(DatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;

        ExternalCityDTO copenhagen = new ExternalCityDTO
        {
            ExternalCityId = CopenhagenId,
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
        externalLocationsClient.Setup(client => client.GetCityByIdAsync(CopenhagenId)).ReturnsAsync(copenhagen);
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
        // Arrange
        int year = 2027;
        int month = 7;
        int day = 1;
        int hour = 0;
        int minute = 0;
        int second = 0;
        int daysAfterStart = 5;
        DateTimeKind kind = DateTimeKind.Utc;

        DateTime startDate = new DateTime(year, month, day, hour, minute, second, kind);
        DateTime endDate = startDate.AddDays(daysAfterStart);

        // - Create a new user - Anna
        int userId;
        await using (TravelDbContext userContext = _databaseFixture.CreateContext())
        {
            SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(userContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
            RegisterHandler registerHandler = new RegisterHandler(_cities, userAccountRepository, passwordHasher, TimeProvider.System);

            RegisterRequest newUser = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Korikova",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = "Abc123!"
            };

            userId = await registerHandler.RegisterAsync(newUser);
        }

        // - Create Anna's trip with a valid owner, dates, one destination and both notes
        int tripId;
        await using (TravelDbContext createContext = _databaseFixture.CreateContext())
        {
            SqlUserRepository users = new SqlUserRepository(createContext);
            SqlTripRepository trips = new SqlTripRepository(createContext);
            Mock<ICurrentUser> currentUser = new Mock<ICurrentUser>();
            currentUser.Setup(user => user.UserId).Returns(userId);

            CreateTripHandler handler = new CreateTripHandler(users, trips, currentUser.Object, _cities);

            CreateTripRequest request = new CreateTripRequest
            {
                Status = TripStatus.Planned,
                StartDate = startDate,
                EndDate = endDate,
                PlanNotes = "Besøg Tivoli",
                ExperienceNotes = "God mad",
                ExternalCityIds = new List<int> { CopenhagenId }
            };

            CreateTripDTO createdTrip = await handler.CreateTripAsync(request);
            tripId = createdTrip.Id;
        }

        // Act
        // - Read the saved trip back from the database
        await using (TravelDbContext queryContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository trips = new SqlTripRepository(queryContext);

            int? savedOwnerId = await trips.GetTripOwnerIdAsync(tripId);
            TripDetailsDTO savedTrip = (await trips.GetDetailsAsync(tripId))!;

            DateOnly savedStartDate = DateOnly.FromDateTime(savedTrip.StartDate.Value);
            DateOnly savedEndDate = DateOnly.FromDateTime(savedTrip.EndDate.Value);
            string? savedPlanNotes = savedTrip.PlanNotes;
            string? savedExperienceNotes = savedTrip.ExperienceNotes;
            string savedDestination = savedTrip.Cities[0].City;

            var actualTrip = new
            {
                OwnerId = savedOwnerId,
                StartDate = savedStartDate,
                EndDate = savedEndDate,
                PlanNotes = savedPlanNotes,
                ExperienceNotes = savedExperienceNotes,
                Destination = savedDestination
            };

            DateOnly expectedStartDate = new DateOnly(year, month, day);
            DateOnly expectedEndDate = expectedStartDate.AddDays(daysAfterStart);

            var expectedTrip = new
            {
                OwnerId = (int?)userId,
                StartDate = expectedStartDate,
                EndDate = expectedEndDate,
                PlanNotes = "Besøg Tivoli",
                ExperienceNotes = "God mad",
                Destination = "Copenhagen"
            };

            // Assert
            actualTrip.Should().BeEquivalentTo(expectedTrip);
        }
    }
}
