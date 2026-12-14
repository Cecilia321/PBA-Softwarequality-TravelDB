using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Moq;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;
using TravelApp.BusinessLogic.Handlers.ExternalLocations.GetExternalCityAndCountry;
using TravelApp.BusinessLogic.Interfaces.ExternalApiInterfaces;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.Blackbox.AccountTests.P3;

//P3 - T01: Successful registration with profile information.
//P3 - T07: Registration with a duplicate username.

/// <summary>
/// P3-T01 (Integration Test and Postman)
/// P3-T02 (Postman)
/// P3-T03 (Postman)
/// P3-T04 (Postman)
/// P3-T05 (Postman)
/// P3-T06 (Postman)
/// P3-T07
/// </summary>
[Collection("Database")]
public class RegisterIntegrationTests : IAsyncLifetime
{
    private const int CopenhagenId = 2618425;
    private readonly DatabaseFixture _databaseFixture;
    private readonly GetExternalCityAndCountryHandler _cities;
    private readonly FakeTimeProvider _clock;

    public RegisterIntegrationTests(DatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;

        // Use a fixed clock to make the tests deterministic.
        DateTimeOffset fixedTime = new DateTimeOffset(2026, 12, 3, 12, 0, 0, TimeSpan.Zero);
        _clock = new FakeTimeProvider(fixedTime);

        // Arrange external city data.
        ExternalCityDTO copenhagen = new ExternalCityDTO
        {
            ExternalCityId = CopenhagenId,
            Name = "Copenhagen",
            CountryCode = "DK"
        };

        // Arrange external country data.
        ExternalCountryDTO denmark = new ExternalCountryDTO
        {
            Alpha2Code = "DK",
            Name = "Denmark",
            Region = "Europe",
            Subregion = "Northern Europe"
        };

        // Replace the external locations API with a test double.
        // Fjerner afhængigheden af et eksternt API.
        Mock<IExternalLocationsClient> locations = new Mock<IExternalLocationsClient>();

        locations
            .Setup(client => client.GetCityByIdAsync(CopenhagenId))
            .ReturnsAsync(copenhagen);

        locations
            .Setup(client => client.GetCountryByCodeAsync("DK"))
            .ReturnsAsync(denmark);

        // Use the real external location handler.
        _cities = new GetExternalCityAndCountryHandler(locations.Object);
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

    // Test case: P3-T01
    // Test level: Narrow Integration Test
    // Why: Vi bruger en rigtig database for at sikre, at brugeren oprettes med de korrekte konto- og profiloplysninger.
    [Fact]
    public async Task RegisterAsync_WhenRegistrationDataIsValid_ShouldStoreUserWithProfile()
    {
        // Arrange
        RegisterRequest request = new RegisterRequest
        {
            FirstName = "Anna",
            LastName = "Jensen",
            UserName = "Anna_Jensen",
            Password = "Minpersonligkode",
            Birthday = new DateOnly(2000, 5, 10),
            ExternalCityId = CopenhagenId
        };

        int userId;

        await using (TravelDbContext context = _databaseFixture.CreateContext())
        {
            // Use the real repository
            SqlUserAccountRepository repository = new SqlUserAccountRepository(context);
            // Use the real password hasher.
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
            // Use the fixed clock for deterministic timestamps.
            RegisterHandler handler = new RegisterHandler(_cities, repository, passwordHasher, _clock);

            // Act
            userId = await handler.RegisterAsync(request);
        }

        // Read the stored data using a new database context.
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();

        UserAccount savedAccount = await queryContext.UserAccounts
            .AsNoTracking()
            .Include(account => account.TravelUser)
            .ThenInclude(user => user.City)
            .ThenInclude(city => city.Country)
            .SingleAsync(TestContext.Current.CancellationToken);

        // Assert - account information
        userId.Should().BeGreaterThan(0); // Relevant – gyldigt bruger-ID.
        savedAccount.TravelUserId.Should().Be(userId); //Relevant – korrekt relation mellem konto og profil.
        savedAccount.UserName.Should().Be("Anna_Jensen");
        savedAccount.NormalizedUserName.Should().Be("ANNA_JENSEN");
        savedAccount.IsAdmin.Should().BeFalse();

        // Assert - user profile information
        User savedUser = savedAccount.TravelUser;
        savedUser.Id.Should().Be(userId);
        savedUser.FirstName.Should().Be("Anna");
        savedUser.LastName.Should().Be("Jensen");
        savedUser.Birthday.Should().Be(new DateOnly(2000, 5, 10));
        savedUser.CreatedAt.Should().Be(new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc));

        // Assert - home city and country
        savedUser.City.ExternalCityId.Should().Be(CopenhagenId);
        savedUser.City.Name.Should().Be("Copenhagen");
        savedUser.City.Country.Name.Should().Be("Denmark");

        // Ensure that exactly one user profile was stored.
        int userCount = await queryContext.Users.CountAsync(TestContext.Current.CancellationToken);
        userCount.Should().Be(1);
    }

    // Test case: P3-T07
    // Test level: Narrow Integration Test
    // Why: Vi bruger en rigtig database for at sikre, at et eksisterende brugernavn afvises, uden at der oprettes en ekstra konto eller profil.
    [Fact]
    public async Task RegisterAsync_WhenUserNameAlreadyExists_ShouldRejectRegistration()
    {
        // Arrange - create the original user.
        RegisterRequest existingUser = new RegisterRequest
        {
            FirstName = "Anna",
            LastName = "Jensen",
            UserName = "Anna_Jensen",
            Password = "Minpersonligkode",
            Birthday = new DateOnly(2000, 5, 10),
            ExternalCityId = CopenhagenId
        };

        int existingUserId;

        await using (TravelDbContext context = _databaseFixture.CreateContext())
        {
            // Use the real repository
            SqlUserAccountRepository repository = new SqlUserAccountRepository(context);
            // Use the real password hasher.
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
            // Use the fixed clock for deterministic timestamps.
            RegisterHandler handler = new RegisterHandler(_cities, repository, passwordHasher, _clock);

            // Create the user required for this test.
            existingUserId = await handler.RegisterAsync(existingUser);
        }

        // Arrange - another user with the same username.
        RegisterRequest duplicateUser = new RegisterRequest
        {
            FirstName = "Emma",
            LastName = "Hansen",
            UserName = "Anna_Jensen",
            Password = "EnAndenKode",
            Birthday = new DateOnly(2001, 6, 15),
            ExternalCityId = CopenhagenId
        };

        await using (TravelDbContext context = _databaseFixture.CreateContext())
        {
            // Use the real repository
            SqlUserAccountRepository repository = new SqlUserAccountRepository(context);
            // Use the real password hasher.
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
            // Use the fixed clock for deterministic timestamps.
            RegisterHandler handler = new RegisterHandler(_cities, repository, passwordHasher, _clock);

            // Act
            Func<Task> act = () => handler.RegisterAsync(duplicateUser);

            // Assert - verify the expected exception.
            await act.Should().ThrowExactlyAsync<TravelAppConflictException>();
        }

        // Read the database state after the failed registration.
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();
        int accountCount = await queryContext.UserAccounts.CountAsync(TestContext.Current.CancellationToken);
        int userCount = await queryContext.Users.CountAsync(TestContext.Current.CancellationToken);

        // Assert - no additional account or profile was stored.
        accountCount.Should().Be(1);
        userCount.Should().Be(1);

        // Assert - the original user still exists.
        UserAccount savedAccount = await queryContext.UserAccounts
            .AsNoTracking()
            .Include(account => account.TravelUser)
            .SingleAsync(TestContext.Current.CancellationToken);

        savedAccount.TravelUserId.Should().Be(existingUserId);
        savedAccount.UserName.Should().Be("Anna_Jensen");
        savedAccount.TravelUser.FirstName.Should().Be("Anna");
        savedAccount.TravelUser.LastName.Should().Be("Jensen");
        savedAccount.TravelUser.Birthday.Should().Be(new DateOnly(2000, 5, 10));
    }
}