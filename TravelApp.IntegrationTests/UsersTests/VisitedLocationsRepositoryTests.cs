using FluentAssertions;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.UsersTests;

/// <summary>Black-box SQL Server tests for P21, P22 and P23 (FR-10 and FR-11).</summary>
[Collection("Database")]
public class VisitedLocationsRepositoryTests : IAsyncLifetime
{
    private readonly DatabaseFixture _databaseFixture;
    private int _userId;

    private static readonly ImportedCityDTO Copenhagen = new()
    {
        ExternalCityId = 900001,
        CityName = "Copenhagen",
        CountryCode = "DK",
        CountryName = "Denmark",
        ContinentName = "Europe"
    };

    private static readonly ImportedCityDTO Aarhus = new()
    {
        ExternalCityId = 900002,
        CityName = "Aarhus",
        CountryCode = "DK",
        CountryName = "Denmark",
        ContinentName = "Europe"
    };

    private static readonly ImportedCityDTO Odense = new()
    {
        ExternalCityId = 900003,
        CityName = "Odense",
        CountryCode = "DK",
        CountryName = "Denmark",
        ContinentName = "Europe"
    };

    private static readonly ImportedCityDTO Stockholm = new()
    {
        ExternalCityId = 900004,
        CityName = "Stockholm",
        CountryCode = "SE",
        CountryName = "Sweden",
        ContinentName = "Europe"
    };

    private static readonly ImportedCityDTO Rome = new()
    {
        ExternalCityId = 900005,
        CityName = "Rome",
        CountryCode = "IT",
        CountryName = "Italy",
        ContinentName = "Europe"
    };

    private static readonly ImportedCityDTO ParisFrance = new()
    {
        ExternalCityId = 900006,
        CityName = "Paris",
        CountryCode = "FR",
        CountryName = "France",
        ContinentName = "Europe"
    };

    private static readonly ImportedCityDTO ParisUnitedStates = new()
    {
        ExternalCityId = 900007,
        CityName = "Paris",
        CountryCode = "US",
        CountryName = "United States",
        ContinentName = "North America"
    };

    public VisitedLocationsRepositoryTests(DatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;
    }

    public async ValueTask InitializeAsync()
    {
        await _databaseFixture.ResetAsync();

        // Create the user without any trips before each test.
        await using TravelDbContext context = _databaseFixture.CreateContext();
        var accounts = new SqlUserAccountRepository(context);
        var passwordHasher = new AspNetPasswordHasher();

        var account = new NewAccount(
            FirstName: "Anna",
            LastName: "Hansen",
            Birthday: new DateOnly(1990, 1, 1),
            CreatedAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            HomeCity: Copenhagen,
            UserName: "anna_visited",
            NormalizedUserName: "ANNA_VISITED",
            PasswordHash: passwordHasher.Hash("TravelTest42!"));

        var user = await accounts.CreateAsync(account);
        _userId = user.Id;
    }

    public ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }

    // P21-T01: Ingen rejser giver en tom oversigt over besøgte lande.
    [Fact]
    public async Task GetVisitedCountriesAsync_WhenUserHasNoTrips_ShouldReturnEmptyOverview()
    {
        // Arrange
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var actualCountries = await repository.GetVisitedCountriesAsync(_userId);

        // Assert
        actualCountries.Should().BeEmpty();
    }

    // P21-T02: En afsluttet rejse til København viser Danmark i oversigten.
    [Fact]
    public async Task GetVisitedCountriesAsync_WhenUserVisitsDenmark_ShouldReturnDenmark()
    {
        // Arrange
        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var trips = new SqlTripRepository(setupContext);
        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Copenhagen]);

        string[] expectedCountries = ["Denmark"];
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var countries = await repository.GetVisitedCountriesAsync(_userId);
        var actualCountries = countries.Select(country => country.Name);

        // Assert
        actualCountries.Should().BeEquivalentTo(expectedCountries);
    }

    // P21-T03: Besøg i Danmark, Sverige og Italien viser alle tre lande.
    [Fact]
    public async Task GetVisitedCountriesAsync_WhenUserVisitsThreeCountries_ShouldReturnAllThree()
    {
        // Arrange
        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var trips = new SqlTripRepository(setupContext);
        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Copenhagen, Stockholm, Rome]);

        string[] expectedCountries = ["Denmark", "Sweden", "Italy"];
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var countries = await repository.GetVisitedCountriesAsync(_userId);
        var actualCountries = countries.Select(country => country.Name);

        // Assert
        actualCountries.Should().BeEquivalentTo(expectedCountries);
    }

    // P21-T04: To afsluttede rejser til Danmark viser Danmark én gang.
    [Fact]
    public async Task GetVisitedCountriesAsync_WhenUserVisitsSameCountryTwice_ShouldReturnItOnce()
    {
        // Arrange
        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var trips = new SqlTripRepository(setupContext);
        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Copenhagen]);
        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Copenhagen]);

        string[] expectedCountries = ["Denmark"];
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var countries = await repository.GetVisitedCountriesAsync(_userId);
        var actualCountries = countries.Select(country => country.Name);

        // Assert
        actualCountries.Should().BeEquivalentTo(expectedCountries);
    }

    // P21-T05: To besøg i Danmark og ét i Sverige viser hvert land én gang.
    [Fact]
    public async Task GetVisitedCountriesAsync_WhenSomeCountriesRepeat_ShouldReturnEachCountryOnce()
    {
        // Arrange
        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var trips = new SqlTripRepository(setupContext);
        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Copenhagen, Stockholm]);
        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Copenhagen]);

        string[] expectedCountries = ["Denmark", "Sweden"];
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var countries = await repository.GetVisitedCountriesAsync(_userId);
        var actualCountries = countries.Select(country => country.Name);

        // Assert
        actualCountries.Should().BeEquivalentTo(expectedCountries);
    }

    // P22-T01: Ingen rejser giver en tom oversigt over besøgte byer.
    [Fact]
    public async Task GetVisitedCitiesAsync_WhenUserHasNoTrips_ShouldReturnEmptyOverview()
    {
        // Arrange
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var actualCities = await repository.GetVisitedCitiesAsync(_userId);

        // Assert
        actualCities.Should().BeEmpty();
    }

    // P22-T02: En afsluttet rejse til København viser byen i oversigten.
    [Fact]
    public async Task GetVisitedCitiesAsync_WhenUserVisitsCopenhagen_ShouldReturnCopenhagen()
    {
        // Arrange
        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var trips = new SqlTripRepository(setupContext);
        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Copenhagen]);

        string[] expectedCities = ["Copenhagen (Denmark)"];
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var cities = await repository.GetVisitedCitiesAsync(_userId);
        var actualCities = cities.Select(city => $"{city.Name} ({city.Country})");

        // Assert
        actualCities.Should().BeEquivalentTo(expectedCities);
    }

    // P22-T03: Besøg i København og Rom viser begge byer.
    [Fact]
    public async Task GetVisitedCitiesAsync_WhenUserVisitsTwoCities_ShouldReturnBoth()
    {
        // Arrange
        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var trips = new SqlTripRepository(setupContext);
        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Copenhagen, Rome]);

        string[] expectedCities = ["Copenhagen (Denmark)", "Rome (Italy)"];
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var cities = await repository.GetVisitedCitiesAsync(_userId);
        var actualCities = cities.Select(city => $"{city.Name} ({city.Country})");

        // Assert
        actualCities.Should().BeEquivalentTo(expectedCities);
    }

    // P22-T04: To afsluttede rejser til samme by viser byen én gang.
    [Fact]
    public async Task GetVisitedCitiesAsync_WhenUserVisitsSameCityTwice_ShouldReturnItOnce()
    {
        // Arrange
        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var trips = new SqlTripRepository(setupContext);
        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Copenhagen]);
        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Copenhagen]);

        string[] expectedCities = ["Copenhagen (Denmark)"];
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var cities = await repository.GetVisitedCitiesAsync(_userId);
        var actualCities = cities.Select(city => $"{city.Name} ({city.Country})");

        // Assert
        actualCities.Should().BeEquivalentTo(expectedCities);
    }

    // P22-T05: Paris i Frankrig og Paris i USA vises som to forskellige byer.
    [Fact]
    public async Task GetVisitedCitiesAsync_WhenTwoCitiesShareName_ShouldReturnBoth()
    {
        // Arrange
        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var trips = new SqlTripRepository(setupContext);
        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [ParisFrance, ParisUnitedStates]);

        string[] expectedCities = ["Paris (France)", "Paris (United States)"];
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var cities = await repository.GetVisitedCitiesAsync(_userId);
        var actualCities = cities.Select(city => $"{city.Name} ({city.Country})");

        // Assert
        actualCities.Should().BeEquivalentTo(expectedCities);
    }

    // P23-T01: Ingen rejser giver nul besøgte lande på profilen.
    [Fact]
    public async Task GetProfileAsync_WhenUserHasNoTrips_ShouldCountZeroCountries()
    {
        // Arrange
        const int expectedCountryCount = 0;
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var profile = await repository.GetProfileAsync(_userId);
        int? actualCountryCount = profile?.VisitedCountryCount;

        // Assert
        actualCountryCount.Should().Be(expectedCountryCount);
    }

    // P23-T02: En afsluttet rejse til Danmark giver ét besøgt land.
    [Fact]
    public async Task GetProfileAsync_WhenUserVisitsOneCountry_ShouldCountOneCountry()
    {
        // Arrange
        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var trips = new SqlTripRepository(setupContext);
        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Copenhagen]);

        const int expectedCountryCount = 1;
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var profile = await repository.GetProfileAsync(_userId);
        int? actualCountryCount = profile?.VisitedCountryCount;

        // Assert
        actualCountryCount.Should().Be(expectedCountryCount);
    }

    // P23-T03: Tre lande på samme afsluttede rejse giver tre besøgte lande.
    [Fact]
    public async Task GetProfileAsync_WhenOneTripVisitsThreeCountries_ShouldCountThreeCountries()
    {
        // Arrange
        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var trips = new SqlTripRepository(setupContext);
        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Copenhagen, Rome, Stockholm]);

        const int expectedCountryCount = 3;
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var profile = await repository.GetProfileAsync(_userId);
        int? actualCountryCount = profile?.VisitedCountryCount;

        // Assert
        actualCountryCount.Should().Be(expectedCountryCount);
    }

    // P23-T04: Tre afsluttede rejser til samme land tæller landet én gang.
    [Fact]
    public async Task GetProfileAsync_WhenUserVisitsSameCountryThreeTimes_ShouldCountOneCountry()
    {
        // Arrange
        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var trips = new SqlTripRepository(setupContext);
        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Copenhagen]);
        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Copenhagen]);
        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Copenhagen]);

        const int expectedCountryCount = 1;
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var profile = await repository.GetProfileAsync(_userId);
        int? actualCountryCount = profile?.VisitedCountryCount;

        // Assert
        actualCountryCount.Should().Be(expectedCountryCount);
    }

    // P23-T05: To besøg i Danmark og ét i Italien giver to besøgte lande.
    [Fact]
    public async Task GetProfileAsync_WhenSomeCountriesRepeat_ShouldCountEachCountryOnce()
    {
        // Arrange
        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var trips = new SqlTripRepository(setupContext);
        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Copenhagen, Rome]);
        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Copenhagen]);

        const int expectedCountryCount = 2;
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var profile = await repository.GetProfileAsync(_userId);
        int? actualCountryCount = profile?.VisitedCountryCount;

        // Assert
        actualCountryCount.Should().Be(expectedCountryCount);
    }

    // P23-T06: København, Aarhus og Odense tæller som ét besøgt land.
    [Fact]
    public async Task GetProfileAsync_WhenUserVisitsThreeCitiesInDenmark_ShouldCountOneCountry()
    {
        // Arrange
        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var trips = new SqlTripRepository(setupContext);
        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Copenhagen, Aarhus, Odense]);

        const int expectedCountryCount = 1;
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var profile = await repository.GetProfileAsync(_userId);
        int? actualCountryCount = profile?.VisitedCountryCount;

        // Assert
        actualCountryCount.Should().Be(expectedCountryCount);
    }

    // P23-T07: Tre separate rejser med byer i tre lande giver tre besøgte lande.
    [Fact]
    public async Task GetProfileAsync_WhenSeparateTripsVisitThreeCountries_ShouldCountThreeCountries()
    {
        // Arrange
        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var trips = new SqlTripRepository(setupContext);
        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Copenhagen]);
        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Rome]);
        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, _userId, [Stockholm]);

        const int expectedCountryCount = 3;
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var profile = await repository.GetProfileAsync(_userId);
        int? actualCountryCount = profile?.VisitedCountryCount;

        // Assert
        actualCountryCount.Should().Be(expectedCountryCount);
    }
}