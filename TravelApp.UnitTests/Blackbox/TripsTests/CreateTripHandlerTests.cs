using FluentAssertions;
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

/// <summary>Black-box tests for P10, P16 and P18 (oprettelse af rejse, FR-13, FR-14, FR-15-FR-18)</summary>
public class CreateTripHandlerTests
{
    private const int OwnerId = 15;
    private const int CreatedTripId = 101;
    private const int CopenhagenId = 1;

    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<ITripRepository> _trips = new();
    private readonly Mock<ICurrentUser> _currentUser = new();
    private readonly CreateTripHandler _handler;

    public CreateTripHandlerTests()
    {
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

        // Create the handler
        _handler = new CreateTripHandler(_users.Object, _trips.Object, _currentUser.Object, new GetExternalCityAndCountryHandler(locations.Object));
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
        DateTime startDate = DateTime.UtcNow.Date.AddDays(10);
        List<int> externalCityIds = Enumerable.Range(1, destinationCount).ToList();
        CreateTripRequest request = new CreateTripRequest()
        {
            Status = TripStatus.Planned,
            StartDate = startDate,
            EndDate = startDate.AddDays(5),
            PlanNotes = "Besøg Tivoli",
            ExperienceNotes = "God mad",
            ExternalCityIds = externalCityIds
        };

        // Act
        CreateTripDTO trip = await _handler.CreateTripAsync(request);

        // Assert
        trip.Id.Should().Be(CreatedTripId);
    }


    // P10
    // valid partition: destinations missing (null) is treated as no destinations
    [Fact]
    public async Task CreateTripAsync_WhenDestinationsAreNull_ShouldCreateTrip()
    {
        // Arrange
        DateTime startDate = DateTime.UtcNow.Date.AddDays(10);
        CreateTripRequest request = new CreateTripRequest()
        {
            Status = TripStatus.Planned,
            StartDate = startDate,
            EndDate = startDate.AddDays(5),
            PlanNotes = "Besøg Tivoli",
            ExperienceNotes = "God mad",
            ExternalCityIds = null!
        };

        // Act
        CreateTripDTO trip = await _handler.CreateTripAsync(request);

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
        DateTime startDate = DateTime.UtcNow.Date.AddDays(10);
        List<int> externalCityIds = Enumerable.Range(1, destinationCount).ToList();
        CreateTripRequest request = new CreateTripRequest()
        {
            Status = TripStatus.Planned,
            StartDate = startDate,
            EndDate = startDate.AddDays(5),
            PlanNotes = "Besøg Tivoli",
            ExperienceNotes = "God mad",
            ExternalCityIds = externalCityIds
        };

        // Act
        Func<Task> act = () => _handler.CreateTripAsync(request);

        // Assert
        await act.Should().ThrowAsync<TravelAppValidationException>();
        _trips.Verify(trips => trips.CreateTripForUserAndAddCitiesInATranscationAsync(
            It.IsAny<CreateTripDTO>(), It.IsAny<int>(), It.IsAny<IReadOnlyList<ImportedCityDTO>>()), Times.Never);
    }


    // P18-T01: gyldig ejer, datoer, destinationer og noter.
    [Fact]
    public async Task CreateTripAsync_WhenOwnerDatesDestinationsAndNotesAreValid_ShouldCreateTrip()
    {
        // Arrange
        DateTime startDate = DateTime.UtcNow.Date.AddDays(10);
        List<int> externalCityIds = new List<int>();
        externalCityIds.Add(CopenhagenId);
        CreateTripRequest request = new()
        {
            Status = TripStatus.Planned,
            StartDate = startDate,
            EndDate = startDate.AddDays(5),
            PlanNotes = "Besøg Tivoli",
            ExperienceNotes = "God mad",
            ExternalCityIds = externalCityIds
        };

        // Act
        CreateTripDTO trip = await _handler.CreateTripAsync(request);

        // Assert
        trip.Id.Should().Be(CreatedTripId);
    }

    // P18-T02: 0 destinationer, øvrige felter gyldige.
    [Fact]
    public async Task CreateTripAsync_WhenThereAreNoDestinations_ShouldCreateTrip()
    {
        // Arrange
        DateTime startDate = DateTime.UtcNow.Date.AddDays(10);
        List<int> externalCityIds = new List<int>();
        CreateTripRequest request = new CreateTripRequest()
        {
            Status = TripStatus.Planned,
            StartDate = startDate,
            EndDate = startDate.AddDays(5),
            PlanNotes = "Besøg Tivoli",
            ExperienceNotes = "God mad",
            ExternalCityIds = externalCityIds
        };

        // Act
        CreateTripDTO trip = await _handler.CreateTripAsync(request);

        // Assert
        trip.Id.Should().Be(CreatedTripId);
    }

    // P18-T03: ingen start- eller slutdato.
    [Fact]
    public async Task CreateTripAsync_WhenStartAndEndDateAreMissing_ShouldCreateTrip()
    {
        // Arrange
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
        CreateTripDTO trip = await _handler.CreateTripAsync(request);

        // Assert
        trip.Id.Should().Be(CreatedTripId);
    }

    // P18-T04: ingen bruger.
    [Fact]
    public async Task CreateTripAsync_WhenOwnerIsMissing_ShouldRejectCreation()
    {
        // Arrange
        DateTime startDate = DateTime.UtcNow.Date.AddDays(10);
        List<int> externalCityIds = new List<int>();
        externalCityIds.Add(CopenhagenId);
        _users.Setup(users => users.UserExistsAsync(OwnerId)).ReturnsAsync(false);
        CreateTripRequest request = new CreateTripRequest()
        {
            Status = TripStatus.Planned,
            StartDate = startDate,
            EndDate = startDate.AddDays(5),
            PlanNotes = "Besøg Tivoli",
            ExperienceNotes = "God mad",
            ExternalCityIds = externalCityIds
        };

        // Act
        Func<Task> act = () => _handler.CreateTripAsync(request);

        // Assert
        await act.Should().ThrowAsync<TravelAppNotFoundException>();
    }

    // P18-T05: tomme oplevelsesnoter.
    [Fact]
    public async Task CreateTripAsync_WhenExperienceNotesAreEmpty_ShouldCreateTrip()
    {
        // Arrange
        DateTime startDate = DateTime.UtcNow.Date.AddDays(10);
        List<int> externalCityIds = new List<int>();
        externalCityIds.Add(CopenhagenId);
        CreateTripRequest request = new CreateTripRequest()
        {
            Status = TripStatus.Planned,
            StartDate = startDate,
            EndDate = startDate.AddDays(5),
            PlanNotes = "Besøg Tivoli",
            ExperienceNotes = "",
            ExternalCityIds = externalCityIds
        };

        // Act
        CreateTripDTO trip = await _handler.CreateTripAsync(request);

        // Assert
        trip.Id.Should().Be(CreatedTripId);
    }

    // P18-T06: tomme planlægningsnoter.
    [Fact]
    public async Task CreateTripAsync_WhenPlanNotesAreEmpty_ShouldCreateTrip()
    {
        // Arrange
        DateTime startDate = DateTime.UtcNow.Date.AddDays(10);
        List<int> externalCityIds = new List<int>();
        externalCityIds.Add(CopenhagenId);
        CreateTripRequest request = new CreateTripRequest()
        {
            Status = TripStatus.Planned,
            StartDate = startDate,
            EndDate = startDate.AddDays(5),
            PlanNotes = "",
            ExperienceNotes = "God mad",
            ExternalCityIds = externalCityIds
        };

        // Act
        CreateTripDTO trip = await _handler.CreateTripAsync(request);

        // Assert
        trip.Id.Should().Be(CreatedTripId);
    }

    // P16-T01, P16-T02, P16-T03: planlagt, startet og afsluttet.
    [Theory]
    [InlineData(TripStatus.Planned)]
    [InlineData(TripStatus.Started)]
    [InlineData(TripStatus.Completed)]
    public async Task CreateTripAsync_WhenStatusIsKnown_ShouldMarkTripWithThatStatus(TripStatus status)
    {
        // Arrange
        CreateTripRequest request = new CreateTripRequest
        {
            Status = status
        };

        // Act
        CreateTripDTO trip = await _handler.CreateTripAsync(request);

        // Assert
        trip.Status.Should().Be(status);
    }

    // P16-T04: manglende status bliver planlagt ved oprettelse.
    [Fact]
    public async Task CreateTripAsync_WhenStatusIsMissing_ShouldMarkTripAsPlanned()
    {
        // Arrange
        CreateTripRequest request = new CreateTripRequest
        {
            Status = null
        };

        // Act
        CreateTripDTO trip = await _handler.CreateTripAsync(request);

        // Assert
        trip.Status.Should().Be(TripStatus.Planned);
    }

    // P16-T05: ukendt status afvises.
    [Fact]
    public async Task CreateTripAsync_WhenStatusIsUnknown_ShouldRejectCreation()
    {
        // Arrange
        CreateTripRequest request = new CreateTripRequest
        {
            Status = (TripStatus)99 // Uknown status
        };

        // Act
        Func<Task> act = () => _handler.CreateTripAsync(request);

        // Assert
        await act.Should().ThrowAsync<TravelAppValidationException>();
    }
}
