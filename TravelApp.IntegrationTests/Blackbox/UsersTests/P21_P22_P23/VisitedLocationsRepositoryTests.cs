using FluentAssertions;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.Blackbox.UsersTests.P21_P22_P23;

// P21 - Overview of visited countries.
// P22 - Overview of visited cities.
// P23 - Number of visited countries.
// Black-box Testing - Equivalence Partitioning.
// Narrow Integration Testing - Database integration.
// Real repositories and SQL Server database.
// No test doubles.
// Verifies filtering, uniqueness and counting of visited locations.
[Collection("Database")]
public class VisitedLocationsRepositoryTests : IAsyncLifetime
{
    private readonly DatabaseFixture _databaseFixture;

    public VisitedLocationsRepositoryTests(DatabaseFixture databaseFixture)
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

    #region P21: Visited countries
    // Test case: P21-T01
    // Test level: Narrow Integration Test
    // Why: Vi bruger SqlUserRepository til at kontrollere, at en bruger uden rejser
    // får en tom oversigt over besøgte lande fra SQL Server.
    [Fact]
    public async Task GetVisitedCountriesAsync_WhenUserHasNoTrips_ShouldReturnEmptyOverview()
    {
        // Arrange
        var homeCity = new ImportedCityDTO
        {
            ExternalCityId = 900001,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var accounts = new SqlUserAccountRepository(setupContext);
        var passwordHasher = new AspNetPasswordHasher();

        var account = new NewAccount(
            FirstName: "Anna",
            LastName: "Hansen",
            Birthday: new DateOnly(1990, 1, 1),
            CreatedAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            HomeCity: homeCity,
            UserName: "anna_visited",
            NormalizedUserName: "ANNA_VISITED",
            PasswordHash: passwordHasher.Hash("TravelTest42!"));

        var user = await accounts.CreateAsync(account);

        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var actualCountries = await repository.GetVisitedCountriesAsync(user.Id);

        // Assert
        actualCountries.Should().BeEmpty();
    }

    // Test case: P21-T02
    // Test level: Narrow Integration Test
    // Why: Vi bruger SqlUserRepository til at kontrollere, at en afsluttet rejse
    // til København giver Danmark i oversigten over besøgte lande.
    [Fact]
    public async Task GetVisitedCountriesAsync_WhenUserVisitsDenmark_ShouldReturnDenmark()
    {
        // Arrange
        var copenhagen = new ImportedCityDTO
        {
            ExternalCityId = 900001,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        // Prepare the trip destinations.
        ImportedCityDTO[] destinations = new ImportedCityDTO[]
        {
            copenhagen
        };

        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var accounts = new SqlUserAccountRepository(setupContext);
        var trips = new SqlTripRepository(setupContext);
        var passwordHasher = new AspNetPasswordHasher();

        var account = new NewAccount(
            FirstName: "Anna",
            LastName: "Hansen",
            Birthday: new DateOnly(1990, 1, 1),
            CreatedAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            HomeCity: copenhagen,
            UserName: "anna_visited",
            NormalizedUserName: "ANNA_VISITED",
            PasswordHash: passwordHasher.Hash("TravelTest42!"));

        var user = await accounts.CreateAsync(account);

        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations);

        string[] expectedCountryNames = new string[] { "Denmark" };

        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var countries = await repository.GetVisitedCountriesAsync(user.Id);
        var actualCountryNames = countries.Select(country => country.Name);

        // Assert
        actualCountryNames.Should().BeEquivalentTo(expectedCountryNames);
    }

    // Test case: P21-T03
    // Test level: Narrow Integration Test
    // Why: Vi bruger SqlUserRepository til at kontrollere, at besøg i Danmark,
    // Sverige og Italien giver alle tre lande i oversigten.
    [Fact]
    public async Task GetVisitedCountriesAsync_WhenUserVisitsThreeCountries_ShouldReturnAllThree()
    {
        // Arrange
        var copenhagen = new ImportedCityDTO
        {
            ExternalCityId = 900001,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        var stockholm = new ImportedCityDTO
        {
            ExternalCityId = 900004,
            CityName = "Stockholm",
            CountryCode = "SE",
            CountryName = "Sweden",
            ContinentName = "Europe"
        };

        var rome = new ImportedCityDTO
        {
            ExternalCityId = 900005,
            CityName = "Rome",
            CountryCode = "IT",
            CountryName = "Italy",
            ContinentName = "Europe"
        };

        // Prepare the trip destinations.
        ImportedCityDTO[] destinations = new ImportedCityDTO[]
        {
            copenhagen, stockholm, rome
        };

        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var accounts = new SqlUserAccountRepository(setupContext);
        var trips = new SqlTripRepository(setupContext);
        var passwordHasher = new AspNetPasswordHasher();

        var account = new NewAccount(
            FirstName: "Anna",
            LastName: "Hansen",
            Birthday: new DateOnly(1990, 1, 1),
            CreatedAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            HomeCity: copenhagen,
            UserName: "anna_visited",
            NormalizedUserName: "ANNA_VISITED",
            PasswordHash: passwordHasher.Hash("TravelTest42!"));

        var user = await accounts.CreateAsync(account);

        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations);

        string[] expectedCountryNames = new string[] { "Denmark", "Sweden", "Italy" };

        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var countries = await repository.GetVisitedCountriesAsync(user.Id);
        var actualCountryNames = countries.Select(country => country.Name);

        // Assert
        actualCountryNames.Should().BeEquivalentTo(expectedCountryNames);
    }

    // Test case: P21-T04
    // Test level: Narrow Integration Test
    // Why: Vi bruger SqlUserRepository til at kontrollere, at to afsluttede rejser
    // til Danmark kun giver én forekomst af Danmark i oversigten.
    [Fact]
    public async Task GetVisitedCountriesAsync_WhenUserVisitsSameCountryTwice_ShouldReturnItOnce()
    {
        // Arrange
        var copenhagen = new ImportedCityDTO
        {
            ExternalCityId = 900001,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        // Prepare the trip destinations.
        ImportedCityDTO[] destinations = new ImportedCityDTO[]
        {
            copenhagen
        };

        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var accounts = new SqlUserAccountRepository(setupContext);
        var trips = new SqlTripRepository(setupContext);
        var passwordHasher = new AspNetPasswordHasher();

        var account = new NewAccount(
            FirstName: "Anna",
            LastName: "Hansen",
            Birthday: new DateOnly(1990, 1, 1),
            CreatedAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            HomeCity: copenhagen,
            UserName: "anna_visited",
            NormalizedUserName: "ANNA_VISITED",
            PasswordHash: passwordHasher.Hash("TravelTest42!"));

        var user = await accounts.CreateAsync(account);

        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        // Save two separate trips with Copenhagen as the destination.
        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations);
        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations);

        string[] expectedCountryNames = new string[] { "Denmark" };

        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var countries = await repository.GetVisitedCountriesAsync(user.Id);
        var actualCountryNames = countries.Select(country => country.Name);

        // Assert
        actualCountryNames.Should().BeEquivalentTo(expectedCountryNames);
    }

    // Test case: P21-T05
    // Test level: Narrow Integration Test
    // Why: Vi bruger SqlUserRepository til at kontrollere, at to besøg i Danmark
    // og ét i Sverige giver begge lande præcis én gang i oversigten.
    [Fact]
    public async Task GetVisitedCountriesAsync_WhenSomeCountriesRepeat_ShouldReturnEachCountryOnce()
    {
        // Arrange
        var copenhagen = new ImportedCityDTO
        {
            ExternalCityId = 900001,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        var stockholm = new ImportedCityDTO
        {
            ExternalCityId = 900004,
            CityName = "Stockholm",
            CountryCode = "SE",
            CountryName = "Sweden",
            ContinentName = "Europe"
        };

        // Prepare the trip destinations.
        ImportedCityDTO[] destinations = new ImportedCityDTO[]
        {
            copenhagen, stockholm
        };

        // Prepare the trip destinations.
        ImportedCityDTO[] destinations2 = new ImportedCityDTO[]
        {
            copenhagen
        };

        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var accounts = new SqlUserAccountRepository(setupContext);
        var trips = new SqlTripRepository(setupContext);
        var passwordHasher = new AspNetPasswordHasher();

        var account = new NewAccount(
            FirstName: "Anna",
            LastName: "Hansen",
            Birthday: new DateOnly(1990, 1, 1),
            CreatedAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            HomeCity: copenhagen,
            UserName: "anna_visited",
            NormalizedUserName: "ANNA_VISITED",
            PasswordHash: passwordHasher.Hash("TravelTest42!"));

        var user = await accounts.CreateAsync(account);

        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations);
        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations2);

        string[] expectedCountryNames = new string[] { "Denmark", "Sweden" };

        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var countries = await repository.GetVisitedCountriesAsync(user.Id);
        var actualCountryNames = countries.Select(country => country.Name);

        // Assert
        actualCountryNames.Should().BeEquivalentTo(expectedCountryNames);
    }
    #endregion

    #region P22: Visited cities
    // Test case: P22-T01
    // Test level: Narrow Integration Test
    // Why: Vi bruger SqlUserRepository til at kontrollere, at en bruger uden rejser
    // får en tom oversigt over besøgte byer.
    [Fact]
    public async Task GetVisitedCitiesAsync_WhenUserHasNoTrips_ShouldReturnEmptyOverview()
    {
        // Arrange
        var homeCity = new ImportedCityDTO
        {
            ExternalCityId = 900001,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var accounts = new SqlUserAccountRepository(setupContext);
        var passwordHasher = new AspNetPasswordHasher();

        var account = new NewAccount(
            FirstName: "Anna",
            LastName: "Hansen",
            Birthday: new DateOnly(1990, 1, 1),
            CreatedAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            HomeCity: homeCity,
            UserName: "anna_visited",
            NormalizedUserName: "ANNA_VISITED",
            PasswordHash: passwordHasher.Hash("TravelTest42!"));

        var user = await accounts.CreateAsync(account);

        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var actualCities = await repository.GetVisitedCitiesAsync(user.Id);

        // Assert
        actualCities.Should().BeEmpty();
    }

    // Test case: P22-T02
    // Test level: Narrow Integration Test
    // Why: Vi bruger SqlUserRepository til at kontrollere, at en afsluttet rejse
    // til København viser København i oversigten over besøgte byer.
    [Fact]
    public async Task GetVisitedCitiesAsync_WhenUserVisitsCopenhagen_ShouldReturnCopenhagen()
    {
        // Arrange
        var copenhagen = new ImportedCityDTO
        {
            ExternalCityId = 900001,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        // Prepare the trip destinations.
        ImportedCityDTO[] destinations = new ImportedCityDTO[]
        {
            copenhagen
        };

        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var accounts = new SqlUserAccountRepository(setupContext);
        var trips = new SqlTripRepository(setupContext);
        var passwordHasher = new AspNetPasswordHasher();

        var account = new NewAccount(
            FirstName: "Anna",
            LastName: "Hansen",
            Birthday: new DateOnly(1990, 1, 1),
            CreatedAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            HomeCity: copenhagen,
            UserName: "anna_visited",
            NormalizedUserName: "ANNA_VISITED",
            PasswordHash: passwordHasher.Hash("TravelTest42!"));

        var user = await accounts.CreateAsync(account);

        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations);

        string[] expectedCities = new string[] { "Copenhagen (Denmark)" };

        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var cities = await repository.GetVisitedCitiesAsync(user.Id);
        var actualCities = cities.Select(city => $"{city.Name} ({city.Country})");

        // Assert
        actualCities.Should().BeEquivalentTo(expectedCities);
    }

    // Test case: P22-T03
    // Test level: Narrow Integration Test
    // Why: Vi bruger SqlUserRepository til at kontrollere, at besøg i København
    // og Rom giver begge byer i oversigten.
    [Fact]
    public async Task GetVisitedCitiesAsync_WhenUserVisitsTwoCities_ShouldReturnBoth()
    {
        // Arrange
        var copenhagen = new ImportedCityDTO
        {
            ExternalCityId = 900001,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        var rome = new ImportedCityDTO
        {
            ExternalCityId = 900005,
            CityName = "Rome",
            CountryCode = "IT",
            CountryName = "Italy",
            ContinentName = "Europe"
        };

        // Prepare the trip destinations.
        ImportedCityDTO[] destinations = new ImportedCityDTO[]
        {
            copenhagen, rome
        };

        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var accounts = new SqlUserAccountRepository(setupContext);
        var trips = new SqlTripRepository(setupContext);
        var passwordHasher = new AspNetPasswordHasher();

        var account = new NewAccount(
            FirstName: "Anna",
            LastName: "Hansen",
            Birthday: new DateOnly(1990, 1, 1),
            CreatedAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            HomeCity: copenhagen,
            UserName: "anna_visited",
            NormalizedUserName: "ANNA_VISITED",
            PasswordHash: passwordHasher.Hash("TravelTest42!"));

        var user = await accounts.CreateAsync(account);

        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations);

        string[] expectedCities = new string[] { "Copenhagen (Denmark)", "Rome (Italy)" };

        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var cities = await repository.GetVisitedCitiesAsync(user.Id);
        var actualCities = cities.Select(city => $"{city.Name} ({city.Country})");

        // Assert
        actualCities.Should().BeEquivalentTo(expectedCities);
    }

    // Test case: P22-T04
    // Test level: Narrow Integration Test
    // Why: Vi bruger SqlUserRepository til at kontrollere, at to afsluttede rejser
    // til København kun giver én forekomst af byen i oversigten.
    [Fact]
    public async Task GetVisitedCitiesAsync_WhenUserVisitsSameCityTwice_ShouldReturnItOnce()
    {
        // Arrange
        var copenhagen = new ImportedCityDTO
        {
            ExternalCityId = 900001,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        // Prepare the trip destinations.
        ImportedCityDTO[] destinations = new ImportedCityDTO[]
        {
            copenhagen
        };

        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var accounts = new SqlUserAccountRepository(setupContext);
        var trips = new SqlTripRepository(setupContext);
        var passwordHasher = new AspNetPasswordHasher();

        var account = new NewAccount(
            FirstName: "Anna",
            LastName: "Hansen",
            Birthday: new DateOnly(1990, 1, 1),
            CreatedAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            HomeCity: copenhagen,
            UserName: "anna_visited",
            NormalizedUserName: "ANNA_VISITED",
            PasswordHash: passwordHasher.Hash("TravelTest42!"));

        var user = await accounts.CreateAsync(account);

        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations);
        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations);

        string[] expectedCities = new string[] { "Copenhagen (Denmark)" };

        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var cities = await repository.GetVisitedCitiesAsync(user.Id);
        var actualCities = cities.Select(city => $"{city.Name} ({city.Country})");

        // Assert
        actualCities.Should().BeEquivalentTo(expectedCities);
    }

    // Test case: P22-T05
    // Test level: Narrow Integration Test
    // Why: Vi bruger SqlUserRepository til at kontrollere, at Paris i Frankrig
    // og Paris i USA vises som to forskellige byer, selv om de har samme navn.
    [Fact]
    public async Task GetVisitedCitiesAsync_WhenTwoCitiesShareName_ShouldReturnBoth()
    {
        // Arrange
        var homeCity = new ImportedCityDTO
        {
            ExternalCityId = 900001,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        var parisFrance = new ImportedCityDTO
        {
            ExternalCityId = 900006,
            CityName = "Paris",
            CountryCode = "FR",
            CountryName = "France",
            ContinentName = "Europe"
        };

        var parisUnitedStates = new ImportedCityDTO
        {
            ExternalCityId = 900007,
            CityName = "Paris",
            CountryCode = "US",
            CountryName = "United States",
            ContinentName = "North America"
        };

        // Prepare the trip destinations.
        ImportedCityDTO[] destinations = new ImportedCityDTO[]
        {
            parisFrance, parisUnitedStates
        };

        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var accounts = new SqlUserAccountRepository(setupContext);
        var trips = new SqlTripRepository(setupContext);
        var passwordHasher = new AspNetPasswordHasher();

        var account = new NewAccount(
            FirstName: "Anna",
            LastName: "Hansen",
            Birthday: new DateOnly(1990, 1, 1),
            CreatedAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            HomeCity: homeCity,
            UserName: "anna_visited",
            NormalizedUserName: "ANNA_VISITED",
            PasswordHash: passwordHasher.Hash("TravelTest42!"));

        var user = await accounts.CreateAsync(account);

        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations);

        string[] expectedCities = new string[] { "Paris (France)", "Paris (United States)" };

        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var cities = await repository.GetVisitedCitiesAsync(user.Id);
        var actualCities = cities.Select(city => $"{city.Name} ({city.Country})");

        // Assert
        actualCities.Should().BeEquivalentTo(expectedCities);
    }
    #endregion

    #region P23: Visited country count
    // Test case: P23-T01
    // Test level: Narrow Integration Test
    // Why: Vi læser profilen gennem SqlUserRepository og kontrollerer,
    // at en bruger uden rejser har nul besøgte lande.
    [Fact]
    public async Task GetProfileAsync_WhenUserHasNoTrips_ShouldCountZeroCountries()
    {
        // Arrange
        var homeCity = new ImportedCityDTO
        {
            ExternalCityId = 900001,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var accounts = new SqlUserAccountRepository(setupContext);
        var passwordHasher = new AspNetPasswordHasher();

        var account = new NewAccount(
            FirstName: "Anna",
            LastName: "Hansen",
            Birthday: new DateOnly(1990, 1, 1),
            CreatedAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            HomeCity: homeCity,
            UserName: "anna_visited",
            NormalizedUserName: "ANNA_VISITED",
            PasswordHash: passwordHasher.Hash("TravelTest42!"));

        var user = await accounts.CreateAsync(account);
        const int expectedCountryCount = 0;

        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var profile = await repository.GetProfileAsync(user.Id);
        int? actualCountryCount = profile?.VisitedCountryCount;

        // Assert
        actualCountryCount.Should().Be(expectedCountryCount);
    }

    // Test case: P23-T02
    // Test level: Narrow Integration Test
    // Why: Vi læser profilen gennem SqlUserRepository og kontrollerer,
    // at én afsluttet rejse til Danmark giver ét besøgt land.
    [Fact]
    public async Task GetProfileAsync_WhenUserVisitsOneCountry_ShouldCountOneCountry()
    {
        // Arrange
        var copenhagen = new ImportedCityDTO
        {
            ExternalCityId = 900001,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        // Prepare the trip destinations.
        ImportedCityDTO[] destinations = new ImportedCityDTO[]
        {
            copenhagen
        };

        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var accounts = new SqlUserAccountRepository(setupContext);
        var trips = new SqlTripRepository(setupContext);
        var passwordHasher = new AspNetPasswordHasher();

        var account = new NewAccount(
            FirstName: "Anna",
            LastName: "Hansen",
            Birthday: new DateOnly(1990, 1, 1),
            CreatedAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            HomeCity: copenhagen,
            UserName: "anna_visited",
            NormalizedUserName: "ANNA_VISITED",
            PasswordHash: passwordHasher.Hash("TravelTest42!"));

        var user = await accounts.CreateAsync(account);

        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations);

        const int expectedCountryCount = 1;

        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var profile = await repository.GetProfileAsync(user.Id);
        int? actualCountryCount = profile?.VisitedCountryCount;

        // Assert
        actualCountryCount.Should().Be(expectedCountryCount);
    }

    // Test case: P23-T03
    // Test level: Narrow Integration Test
    // Why: Vi læser profilen gennem SqlUserRepository og kontrollerer,
    // at besøg i tre forskellige lande på samme rejse giver tre besøgte lande.
    [Fact]
    public async Task GetProfileAsync_WhenOneTripVisitsThreeCountries_ShouldCountThreeCountries()
    {
        // Arrange
        var copenhagen = new ImportedCityDTO
        {
            ExternalCityId = 900001,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        var rome = new ImportedCityDTO
        {
            ExternalCityId = 900005,
            CityName = "Rome",
            CountryCode = "IT",
            CountryName = "Italy",
            ContinentName = "Europe"
        };

        var stockholm = new ImportedCityDTO
        {
            ExternalCityId = 900004,
            CityName = "Stockholm",
            CountryCode = "SE",
            CountryName = "Sweden",
            ContinentName = "Europe"
        };

        // Prepare the trip destinations.
        ImportedCityDTO[] destinations = new ImportedCityDTO[]
        {
            copenhagen, rome, stockholm
        };

        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var accounts = new SqlUserAccountRepository(setupContext);
        var trips = new SqlTripRepository(setupContext);
        var passwordHasher = new AspNetPasswordHasher();

        var account = new NewAccount(
            FirstName: "Anna",
            LastName: "Hansen",
            Birthday: new DateOnly(1990, 1, 1),
            CreatedAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            HomeCity: copenhagen,
            UserName: "anna_visited",
            NormalizedUserName: "ANNA_VISITED",
            PasswordHash: passwordHasher.Hash("TravelTest42!"));

        var user = await accounts.CreateAsync(account);

        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations);

        const int expectedCountryCount = 3;

        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var profile = await repository.GetProfileAsync(user.Id);
        int? actualCountryCount = profile?.VisitedCountryCount;

        // Assert
        actualCountryCount.Should().Be(expectedCountryCount);
    }

    // Test case: P23-T04
    // Test level: Narrow Integration Test
    // Why: Vi læser profilen gennem SqlUserRepository og kontrollerer,
    // at tre afsluttede rejser til samme land kun tæller landet én gang.
    [Fact]
    public async Task GetProfileAsync_WhenUserVisitsSameCountryThreeTimes_ShouldCountOneCountry()
    {
        // Arrange
        var copenhagen = new ImportedCityDTO
        {
            ExternalCityId = 900001,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        // Prepare the trip destinations.
        ImportedCityDTO[] destinations = new ImportedCityDTO[]
        {
            copenhagen
        };

        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var accounts = new SqlUserAccountRepository(setupContext);
        var trips = new SqlTripRepository(setupContext);
        var passwordHasher = new AspNetPasswordHasher();

        var account = new NewAccount(
            FirstName: "Anna",
            LastName: "Hansen",
            Birthday: new DateOnly(1990, 1, 1),
            CreatedAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            HomeCity: copenhagen,
            UserName: "anna_visited",
            NormalizedUserName: "ANNA_VISITED",
            PasswordHash: passwordHasher.Hash("TravelTest42!"));

        var user = await accounts.CreateAsync(account);

        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations);
        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations);
        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations);

        const int expectedCountryCount = 1;

        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var profile = await repository.GetProfileAsync(user.Id);
        int? actualCountryCount = profile?.VisitedCountryCount;

        // Assert
        actualCountryCount.Should().Be(expectedCountryCount);
    }

    // Test case: P23-T05
    // Test level: Narrow Integration Test
    // Why: Vi læser profilen gennem SqlUserRepository og kontrollerer,
    // at to besøg i Danmark og ét i Italien giver to besøgte lande.
    [Fact]
    public async Task GetProfileAsync_WhenSomeCountriesRepeat_ShouldCountEachCountryOnce()
    {
        // Arrange
        var copenhagen = new ImportedCityDTO
        {
            ExternalCityId = 900001,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        var rome = new ImportedCityDTO
        {
            ExternalCityId = 900005,
            CityName = "Rome",
            CountryCode = "IT",
            CountryName = "Italy",
            ContinentName = "Europe"
        };

        // Prepare the trip destinations.
        ImportedCityDTO[] destinations = new ImportedCityDTO[]
        {
            copenhagen, rome
        };

        // Prepare the trip destinations.
        ImportedCityDTO[] destination = new ImportedCityDTO[]
        {
            copenhagen
        };

        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var accounts = new SqlUserAccountRepository(setupContext);
        var trips = new SqlTripRepository(setupContext);
        var passwordHasher = new AspNetPasswordHasher();

        var account = new NewAccount(
            FirstName: "Anna",
            LastName: "Hansen",
            Birthday: new DateOnly(1990, 1, 1),
            CreatedAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            HomeCity: copenhagen,
            UserName: "anna_visited",
            NormalizedUserName: "ANNA_VISITED",
            PasswordHash: passwordHasher.Hash("TravelTest42!"));

        var user = await accounts.CreateAsync(account);

        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations);
        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destination);

        const int expectedCountryCount = 2;

        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var profile = await repository.GetProfileAsync(user.Id);
        int? actualCountryCount = profile?.VisitedCountryCount;

        // Assert
        actualCountryCount.Should().Be(expectedCountryCount);
    }

    // Test case: P23-T06
    // Test level: Narrow Integration Test
    // Why: Vi læser profilen gennem SqlUserRepository og kontrollerer,
    // at København, Aarhus og Odense tilsammen tæller som ét besøgt land.
    [Fact]
    public async Task GetProfileAsync_WhenUserVisitsThreeCitiesInDenmark_ShouldCountOneCountry()
    {
        // Arrange
        var copenhagen = new ImportedCityDTO
        {
            ExternalCityId = 900001,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        var aarhus = new ImportedCityDTO
        {
            ExternalCityId = 900002,
            CityName = "Aarhus",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        var odense = new ImportedCityDTO
        {
            ExternalCityId = 900003,
            CityName = "Odense",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        // Prepare the trip destinations.
        ImportedCityDTO[] destinations = new ImportedCityDTO[]
        {
            copenhagen, aarhus, odense
        };

        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var accounts = new SqlUserAccountRepository(setupContext);
        var trips = new SqlTripRepository(setupContext);
        var passwordHasher = new AspNetPasswordHasher();

        var account = new NewAccount(
            FirstName: "Anna",
            LastName: "Hansen",
            Birthday: new DateOnly(1990, 1, 1),
            CreatedAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            HomeCity: copenhagen,
            UserName: "anna_visited",
            NormalizedUserName: "ANNA_VISITED",
            PasswordHash: passwordHasher.Hash("TravelTest42!"));

        var user = await accounts.CreateAsync(account);

        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations);

        const int expectedCountryCount = 1;

        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var profile = await repository.GetProfileAsync(user.Id);
        int? actualCountryCount = profile?.VisitedCountryCount;

        // Assert
        actualCountryCount.Should().Be(expectedCountryCount);
    }

    // Test case: P23-T07
    // Test level: Narrow Integration Test
    // Why: Vi læser profilen gennem SqlUserRepository og kontrollerer,
    // at tre separate rejser til tre forskellige lande giver tre besøgte lande.
    [Fact]
    public async Task GetProfileAsync_WhenSeparateTripsVisitThreeCountries_ShouldCountThreeCountries()
    {
        // Arrange
        var copenhagen = new ImportedCityDTO
        {
            ExternalCityId = 900001,
            CityName = "Copenhagen",
            CountryCode = "DK",
            CountryName = "Denmark",
            ContinentName = "Europe"
        };

        var rome = new ImportedCityDTO
        {
            ExternalCityId = 900005,
            CityName = "Rome",
            CountryCode = "IT",
            CountryName = "Italy",
            ContinentName = "Europe"
        };

        var stockholm = new ImportedCityDTO
        {
            ExternalCityId = 900004,
            CityName = "Stockholm",
            CountryCode = "SE",
            CountryName = "Sweden",
            ContinentName = "Europe"
        };

        // Prepare the trip destinations.
        ImportedCityDTO[] destination1 = new ImportedCityDTO[]
        {
            copenhagen
        };

        // Prepare the trip destinations.
        ImportedCityDTO[] destinations2 = new ImportedCityDTO[]
        {
            rome
        };

        // Prepare the trip destinations.
        ImportedCityDTO[] destinations3 = new ImportedCityDTO[]
        {
            stockholm
        };

        await using TravelDbContext setupContext = _databaseFixture.CreateContext();
        var accounts = new SqlUserAccountRepository(setupContext);
        var trips = new SqlTripRepository(setupContext);
        var passwordHasher = new AspNetPasswordHasher();

        var account = new NewAccount(
            FirstName: "Anna",
            LastName: "Hansen",
            Birthday: new DateOnly(1990, 1, 1),
            CreatedAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            HomeCity: copenhagen,
            UserName: "anna_visited",
            NormalizedUserName: "ANNA_VISITED",
            PasswordHash: passwordHasher.Hash("TravelTest42!"));

        var user = await accounts.CreateAsync(account);

        var completedTrip = new CreateTripDTO
        {
            Status = TripStatus.Completed,
            IsCompleted = true
        };

        // Save each destination on a separate trip.
        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destination1);
        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations2);
        await trips.CreateTripForUserAndAddCitiesInATranscationAsync(completedTrip, user.Id, destinations3);

        const int expectedCountryCount = 3;

        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        var repository = new SqlUserRepository(queryContext);

        // Act
        var profile = await repository.GetProfileAsync(user.Id);
        int? actualCountryCount = profile?.VisitedCountryCount;

        // Assert
        actualCountryCount.Should().Be(expectedCountryCount);
    }
}
    #endregion