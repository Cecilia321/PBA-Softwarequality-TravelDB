using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Moq;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;
using TravelApp.BusinessLogic.Handlers.ExternalLocations.GetExternalCityAndCountry;
using TravelApp.BusinessLogic.Interfaces.ExternalApiInterfaces;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.SQLRepositories;

// P7-T01 - NFR-03: Secure password storage.
// Black-box Testing - Equivalence Partitioning.
// Narrow Integration Testing - Database integration.
// Real repository, SQL Server database and PasswordHasher.
// External Locations API is stubbed.
// FakeTimeProvider replaces the system clock.
// Verifies that passwords are stored as valid hashes, not plain text.

/// <summary>
/// P7-T01
/// </summary>
namespace TravelApp.IntegrationTests.Blackbox.AuthTests.P7
{
    [Collection("Database")]
    public class PasswordHasherTests : IAsyncLifetime
    {
        private const int CopenhagenId = 2618425;

        private readonly DatabaseFixture _databaseFixture;
        private readonly GetExternalCityAndCountryHandler _cities;
        private readonly FakeTimeProvider _clock;

        public PasswordHasherTests(DatabaseFixture databaseFixture)
        {
            _databaseFixture = databaseFixture;
            // Use a fixed clock to make the test deterministic.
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


        // Test case: P7-T01
        // Test level: Narrow Integration Test
        // Why: Vi bruger en rigtig database og password hasher for at sikre,
        // at adgangskoden gemmes som en verificerbar hash og ikke i ren tekst.
        [Fact]
        public async Task RegisterAsync_WhenUserIsRegistered_ShouldStorePasswordAsHash()
        {
            // Arrange
            const string password = "MySecurePassword123!";

            RegisterRequest request = new RegisterRequest
            {
                FirstName = "John",
                LastName = "Doe",
                Birthday = new DateOnly(1990, 1, 1),
                ExternalCityId = CopenhagenId,
                UserName = "johndoe",
                Password = password
            };

            int userId;

            await using (TravelDbContext userContext = _databaseFixture.CreateContext())
            {
                SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(userContext);
                AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
                RegisterHandler registerHandler = new RegisterHandler(_cities, userAccountRepository, passwordHasher, _clock);

                // Act
                userId = await registerHandler.RegisterAsync(request);
            }

            // Assert - retrieve the persisted account using a new context.
            await using TravelDbContext queryContext = _databaseFixture.CreateContext();

            UserAccount savedAccount = await queryContext.UserAccounts
                .AsNoTracking()
                .SingleAsync(account => account.TravelUserId == userId, TestContext.Current.CancellationToken);

            // Verify that a password hash was stored.
            savedAccount.PasswordHash.Should().NotBeNullOrWhiteSpace();

            //Verify that the password is not stored as plain text.
            savedAccount.PasswordHash.Should().NotBe(password);

            //Verify the stored hash using ASP.NET Core Identity.
            PasswordHasher<string> verifier = new PasswordHasher<string>();
            PasswordVerificationResult verificationResult =
                verifier.VerifyHashedPassword(string.Empty, savedAccount.PasswordHash, password);
            verificationResult.Should().NotBe(PasswordVerificationResult.Failed);
        }
    }
}
