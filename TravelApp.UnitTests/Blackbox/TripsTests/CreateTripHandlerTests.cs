using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Handlers.Trips.CreateTrip;
using TravelApp.BusinessLogic.Models;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.UnitTests.Blackbox.TripsTests;

/// <summary>Black-box tests for P10, P16-T04 and P18-T02–T06 (oprettelse af rejse, FR-13–FR-18). P16-T01–T03 and P16-T05 live in <see cref="TripRulesTests"/>. P18-T01 is an integration test.</summary>
public class CreateTripHandlerTests
{
    private const int OwnerId = 15;
    private const int CreatedTripId = 101;
    private const int CopenhagenId = 1;

    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<ITripRepository> _trips = new();
    private readonly Mock<ICurrentUser> _currentUser = new();
    private readonly GetExternalCityAndCountryHandler _cities;
    private readonly FakeTimeProvider _clock;

    public CreateTripHandlerTests()
    {
        int clockYear = 2026;
        int clockMonth = 12;
        int clockDay = 3;
        DateTimeOffset clockTime = new DateTimeOffset(clockYear, clockMonth, clockDay, 0, 0, 0, TimeSpan.Zero);
        _clock = new FakeTimeProvider(clockTime);

        // Setup City and Country objects
        ExternalCityDTO copenhagen = new ExternalCityDTO
        {
            ExternalCityId = CopenhagenId,
            Name = "København",
            CountryCode = "DK"
        };

        ExternalCountryDTO denmark = new ExternalCountryDTO
        {
            Name = "Denmark",
            Alpha2Code = copenhagen.CountryCode,
            Region = "Europe",
            Subregion = "Northern Europe"
        };

        // Setup Mock for ExternalLocationsClient
        Mock<IExternalLocationsClient> locations = new Mock<IExternalLocationsClient>();
        locations
            .Setup(client => client.GetCityByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((int id) => new ExternalCityDTO
            {
                ExternalCityId = id,
                Name = $"By {id}",
                CountryCode = copenhagen.CountryCode
            });
        locations
            .Setup(client => client.GetCountryByCodeAsync(copenhagen.CountryCode))
            .ReturnsAsync(denmark);

        // Setup Mock for CurrentUser
        _currentUser.Setup(user => user.UserId).Returns(OwnerId);
        _users.Setup(users => users.UserExistsAsync(OwnerId)).ReturnsAsync(true);

        // Setup Mock for TripRepository
        _trips.Setup(trips => trips
            .CreateTripForUserAndAddCitiesInATranscationAsync(It.IsAny<CreateTripDTO>(), OwnerId, It.IsAny<IReadOnlyList<ImportedCityDTO>>()))
            .ReturnsAsync(CreatedTripId);

        _cities = new GetExternalCityAndCountryHandler(locations.Object);
    }

    // P10
    // valid partition: 0-100 destinations
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(50)]
    [InlineData(99)]
    [InlineData(100)]
    public async Task CreateTripAsync_WhenDestinationCountIsWithinLimit_ShouldCreateTrip(int destinationCount)
    {
        // Arrange
        CreateTripHandler handler = new CreateTripHandler(_users.Object, _trips.Object, _currentUser.Object, _cities, _clock);

        // Setup Start Date
        int startYear = 2026;
        int startMonth = 12;
        int startDay = 13;
        DateTime startDate = new DateTime(startYear, startMonth, startDay);

        // Setup End Date
        int endYear = 2026;
        int endMonth = 12;
        int endDay = 18;
        DateTime endDate = new DateTime(endYear, endMonth, endDay);

        List<int> externalCityIds = Enumerable.Range(1, destinationCount).ToList();
        CreateTripRequest request = new CreateTripRequest()
        {
            Status = TripStatus.Planned,
            StartDate = startDate,
            EndDate = endDate,
            PlanNotes = "Besøg Tivoli",
            ExperienceNotes = "God mad",
            ExternalCityIds = externalCityIds
        };

        // Act
        CreateTripDTO trip = await handler.CreateTripAsync(request);

        // Assert
        trip.Id.Should().Be(CreatedTripId);
    }

    // P10
    // valid partition: destinations missing (null) is treated as no destinations
    [Fact]
    public async Task CreateTripAsync_WhenDestinationsAreNull_ShouldCreateTrip()
    {
        // Arrange
        CreateTripHandler handler = new CreateTripHandler(_users.Object, _trips.Object, _currentUser.Object, _cities, _clock);

        int startYear = 2026;
        int startMonth = 12;
        int startDay = 13;
        DateTime startDate = new DateTime(startYear, startMonth, startDay);

        int endYear = 2026;
        int endMonth = 12;
        int endDay = 18;
        DateTime endDate = new DateTime(endYear, endMonth, endDay);

        CreateTripRequest request = new CreateTripRequest()
        {
            Status = TripStatus.Planned,
            StartDate = startDate,
            EndDate = endDate,
            PlanNotes = "Besøg Tivoli",
            ExperienceNotes = "God mad",
            ExternalCityIds = null!
        };

        // Act
        CreateTripDTO trip = await handler.CreateTripAsync(request);

        // Assert
        trip.Id.Should().Be(CreatedTripId);
    }

    // P10
    // invalid partition: more than 100 destinations
    [Theory]
    [InlineData(101)]
    [InlineData(102)]
    [InlineData(150)]
    public async Task CreateTripAsync_WhenDestinationCountExceedsLimit_ShouldRejectCreation(int destinationCount)
    {
        // Arrange
        CreateTripHandler handler = new CreateTripHandler(_users.Object, _trips.Object, _currentUser.Object, _cities, _clock);

        int startYear = 2026;
        int startMonth = 12;
        int startDay = 13;
        DateTime startDate = new DateTime(startYear, startMonth, startDay);

        int endYear = 2026;
        int endMonth = 12;
        int endDay = 18;
        DateTime endDate = new DateTime(endYear, endMonth, endDay);

        List<int> externalCityIds = Enumerable.Range(1, destinationCount).ToList();
        CreateTripRequest request = new CreateTripRequest()
        {
            Status = TripStatus.Planned,
            StartDate = startDate,
            EndDate = endDate,
            PlanNotes = "Besøg Tivoli",
            ExperienceNotes = "God mad",
            ExternalCityIds = externalCityIds
        };

        // Act
        Func<Task> act = () => handler.CreateTripAsync(request);

        // Assert
        await act.Should().ThrowAsync<TravelAppValidationException>();
    }

    // P18-T01: ER EN INTEGRATION TEST

    // P18-T02: 0 destinationer, øvrige felter gyldige.
    [Fact]
    public async Task CreateTripAsync_WhenThereAreNoDestinations_ShouldCreateTrip()
    {
        // Arrange
        CreateTripHandler handler = new CreateTripHandler(_users.Object, _trips.Object, _currentUser.Object, _cities, _clock);

        int startYear = 2026;
        int startMonth = 12;
        int startDay = 13;
        DateTime startDate = new DateTime(startYear, startMonth, startDay);

        int endYear = 2026;
        int endMonth = 12;
        int endDay = 18;
        DateTime endDate = new DateTime(endYear, endMonth, endDay);

        List<int> externalCityIds = new List<int>();

        CreateTripRequest request = new CreateTripRequest()
        {
            Status = TripStatus.Planned,
            StartDate = startDate,
            EndDate = endDate,
            PlanNotes = "Besøg Tivoli",
            ExperienceNotes = "God mad",
            ExternalCityIds = externalCityIds
        };

        // Act
        CreateTripDTO trip = await handler.CreateTripAsync(request);

        // Assert
        trip.Id.Should().Be(CreatedTripId);
    }

    // P18-T03: ingen start- eller slutdato.
    [Fact]
    public async Task CreateTripAsync_WhenStartAndEndDateAreMissing_ShouldCreateTrip()
    {
        // Arrange
        CreateTripHandler handler = new CreateTripHandler(_users.Object, _trips.Object, _currentUser.Object, _cities, _clock);

        List<int> externalCityIds = new List<int>();
        externalCityIds.Add(CopenhagenId);

        CreateTripRequest request = new CreateTripRequest()
        {
            Status = TripStatus.Planned,
            StartDate = null,
            EndDate = null,
            PlanNotes = "Besøg Tivoli",
            ExperienceNotes = "God mad",
            ExternalCityIds = externalCityIds
        };

        // Act
        CreateTripDTO trip = await handler.CreateTripAsync(request);

        // Assert
        trip.Id.Should().Be(CreatedTripId);
    }

    // P18-T04: ingen bruger.
    [Fact]
    public async Task CreateTripAsync_WhenOwnerIsMissing_ShouldRejectCreation()
    {
        // Arrange
        CreateTripHandler handler = new CreateTripHandler(_users.Object, _trips.Object, _currentUser.Object, _cities, _clock);

        const int missingUserId = 0;
        int startYear = 2026;
        int startMonth = 12;
        int startDay = 13;
        DateTime startDate = new DateTime(startYear, startMonth, startDay);

        int endYear = 2026;
        int endMonth = 12;
        int endDay = 18;
        DateTime endDate = new DateTime(endYear, endMonth, endDay);

        List<int> externalCityIds = new List<int>();
        externalCityIds.Add(CopenhagenId);

        _currentUser.Setup(user => user.UserId).Returns(missingUserId);
        _users.Setup(users => users.UserExistsAsync(missingUserId)).ReturnsAsync(false);

        CreateTripRequest request = new CreateTripRequest()
        {
            Status = TripStatus.Planned,
            StartDate = startDate,
            EndDate = endDate,
            PlanNotes = "Besøg Tivoli",
            ExperienceNotes = "God mad",
            ExternalCityIds = externalCityIds
        };

        // Act
        Func<Task> act = () => handler.CreateTripAsync(request);

        // Assert
        await act.Should().ThrowAsync<TravelAppNotFoundException>();
    }

    // P18-T05: tomme oplevelsesnoter.
    [Fact]
    public async Task CreateTripAsync_WhenExperienceNotesAreEmpty_ShouldCreateTrip()
    {
        // Arrange
        CreateTripHandler handler = new CreateTripHandler(_users.Object, _trips.Object, _currentUser.Object, _cities, _clock);

        int startYear = 2026;
        int startMonth = 12;
        int startDay = 13;
        DateTime startDate = new DateTime(startYear, startMonth, startDay);

        int endYear = 2026;
        int endMonth = 12;
        int endDay = 18;
        DateTime endDate = new DateTime(endYear, endMonth, endDay);

        List<int> externalCityIds = new List<int>();
        externalCityIds.Add(CopenhagenId);

        CreateTripRequest request = new CreateTripRequest()
        {
            Status = TripStatus.Planned,
            StartDate = startDate,
            EndDate = endDate,
            PlanNotes = "Besøg Tivoli",
            ExperienceNotes = "",
            ExternalCityIds = externalCityIds
        };

        // Act
        CreateTripDTO trip = await handler.CreateTripAsync(request);

        // Assert
        trip.Id.Should().Be(CreatedTripId);
    }

    // P18-T06: tomme planlægningsnoter.
    [Fact]
    public async Task CreateTripAsync_WhenPlanNotesAreEmpty_ShouldCreateTrip()
    {
        // Arrange
        CreateTripHandler handler = new CreateTripHandler(_users.Object, _trips.Object, _currentUser.Object, _cities, _clock);

        int startYear = 2026;
        int startMonth = 12;
        int startDay = 13;
        DateTime startDate = new DateTime(startYear, startMonth, startDay);

        int endYear = 2026;
        int endMonth = 12;
        int endDay = 18;
        DateTime endDate = new DateTime(endYear, endMonth, endDay);

        List<int> externalCityIds = new List<int>();
        externalCityIds.Add(CopenhagenId);

        CreateTripRequest request = new CreateTripRequest()
        {
            Status = TripStatus.Planned,
            StartDate = startDate,
            EndDate = endDate,
            PlanNotes = "",
            ExperienceNotes = "God mad",
            ExternalCityIds = externalCityIds
        };

        // Act
        CreateTripDTO trip = await handler.CreateTripAsync(request);

        // Assert
        trip.Id.Should().Be(CreatedTripId);
    }

    // P16-T04: manglende status bliver planlagt ved oprettelse.
    [Fact]
    public async Task CreateTripAsync_WhenStatusIsMissing_ShouldMarkTripAsPlanned()
    {
        // Arrange
        CreateTripHandler handler = new CreateTripHandler(_users.Object, _trips.Object, _currentUser.Object, _cities, _clock);

        CreateTripRequest request = new CreateTripRequest
        {
            Status = null
        };

        // Act
        CreateTripDTO trip = await handler.CreateTripAsync(request);

        // Assert
        trip.Status.Should().Be(TripStatus.Planned);
    }
}
