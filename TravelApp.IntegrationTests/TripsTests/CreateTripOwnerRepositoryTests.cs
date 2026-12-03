using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.DTOs.Users;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.TripsTests;

/// <summary>Black-box database tests for P17 (en rejse skal være tilknyttet en bruger, FR-15).</summary>
[Collection("Database")]
public class CreateTripOwnerRepositoryTests : IAsyncLifetime
{
    private const int CopenhagenId = 2618425; // Copenhagen Countries.Dev Id from https://countries.dev/place/2618425
    private const int MissingUserId = 0;
    private const int UnknownUserId = 999;

    private readonly DatabaseFixture _databaseFixture;
    private readonly GetExternalCityAndCountryHandler _cities;

    public CreateTripOwnerRepositoryTests(DatabaseFixture databaseFixture)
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

    // P17-T01: eksisterende bruger. Rejsen knyttes til brugeren.
    [Fact]
    public async Task CreateTripForUserAsync_WhenTheUserExists_ShouldSaveTheTripForThatUser()
    {
        // Arrange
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

        // - Save a trip for Anna
        int tripId;
        await using (TravelDbContext tripContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository tripRepository = new SqlTripRepository(tripContext);

            CreateTripDTO trip = new CreateTripDTO
            {
                StartDate = null,
                EndDate = null,
                PlanNotes = null,
                ExperienceNotes = null,
                IsCompleted = false,
                Status = TripStatus.Planned
            };

            tripId = await tripRepository.CreateTripForUserAsync(trip, userId);
        }

        // Act
        // - Read the saved trip back from the database
        await using (TravelDbContext queryContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository tripRepository = new SqlTripRepository(queryContext);

            int? savedOwnerId = await tripRepository.GetTripOwnerIdAsync(tripId);

            // Assert
            savedOwnerId.Should().Be(userId);
        }
    }

    // P17-T02: ingen bruger. Rejse uden ejer afvises.
    [Fact]
    public async Task CreateTripForUserAsync_WhenThereIsNoUser_ShouldRejectTheTrip()
    {
        // Arrange
        await using (TravelDbContext tripContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository tripRepository = new SqlTripRepository(tripContext);

            CreateTripDTO trip = new CreateTripDTO
            {
                StartDate = null,
                EndDate = null,
                PlanNotes = null,
                ExperienceNotes = null,
                IsCompleted = false,
                Status = TripStatus.Planned
            };

            // Act
            Func<Task> act = () => tripRepository.CreateTripForUserAsync(trip, MissingUserId);

            // Assert
            await act.Should().ThrowAsync<DbUpdateException>();
        }
    }

    // P17-T03: ikke-eksisterende bruger. Rejse med ukendt bruger afvises.
    [Fact]
    public async Task CreateTripForUserAsync_WhenTheUserDoesNotExist_ShouldRejectTheTrip()
    {
        // Arrange
        await using (TravelDbContext tripContext = _databaseFixture.CreateContext())
        {
            SqlTripRepository tripRepository = new SqlTripRepository(tripContext);

            CreateTripDTO trip = new CreateTripDTO
            {
                StartDate = null,
                EndDate = null,
                PlanNotes = null,
                ExperienceNotes = null,
                IsCompleted = false,
                Status = TripStatus.Planned
            };

            // Act
            Func<Task> act = () => tripRepository.CreateTripForUserAsync(trip, UnknownUserId);

            // Assert
            await act.Should().ThrowAsync<DbUpdateException>();
        }
    }
}
