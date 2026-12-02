using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.AuthTests
{
    [Collection("Database")]
    public class PasswordHasherTests : IAsyncLifetime
    {
        private readonly DatabaseFixture _databaseFixture;
        private readonly GetExternalCityAndCountryHandler _cities;

        AspNetPasswordHasher _passwordHasher;

        private const int CopenhagenId = 2618425;

        public PasswordHasherTests(DatabaseFixture databaseFixture)
        {
            _databaseFixture = databaseFixture;
            _passwordHasher = new AspNetPasswordHasher();

            // Mock the external locations API.
            Mock<IExternalLocationsClient> locations = new();

            locations
                .Setup(client => client.GetCityByIdAsync(CopenhagenId))
                .ReturnsAsync(new ExternalCityDTO
                {
                    ExternalCityId = CopenhagenId,
                    Name = "Copenhagen",
                    CountryCode = "DK"
                });

            locations
                .Setup(client => client.GetCountryByCodeAsync("DK"))
                .ReturnsAsync(new ExternalCountryDTO
                {
                    Alpha2Code = "DK",
                    Name = "Denmark",
                    Region = "Europe",
                    Subregion = "Northern Europe"
                });

            // Create the external location handler.
            _cities = new GetExternalCityAndCountryHandler(locations.Object);
        }

        public async ValueTask InitializeAsync()
        {
            await _databaseFixture.ResetAsync();
        }

        public ValueTask DisposeAsync()
        {
            return ValueTask.CompletedTask;
        }

        // P7 - Password is hashed
        [Fact]
        public async Task PasswordHasher_HashingPassword_ShouldBeHashed()
        {
            // Arrange
            const string password = "MySecurePassword123!";

            RegisterRequest newUser = new RegisterRequest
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
                SqlUserAccountRepository userAccountRepository =
                    new SqlUserAccountRepository(userContext);

                AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();

                RegisterHandler registerHandler = new RegisterHandler(
                    _cities,
                    userAccountRepository,
                    passwordHasher,
                    TimeProvider.System);

                // Act
                userId = await registerHandler.RegisterAsync(newUser);
            }

            // Retrieve the stored password hash from the database.
            await using (TravelDbContext queryContext = _databaseFixture.CreateContext())
            {
                SqlUserAccountRepository userAccountRepository =
                    new SqlUserAccountRepository(queryContext);

                var userInfo = await userAccountRepository.FindAsync(newUser.UserName);

                bool passwordHashed = _passwordHasher.Verify(userInfo!.PasswordHash, password);

                // Assert
                passwordHashed.Should().BeTrue();
            }
        }

        // P7 - Password is not stored as plain text
        [Fact]
        public async Task PasswordHasher_HashingPassword_ShouldNotBePlain()
        {
            // Arrange
            const string password = "MySecurePassword123!";

            RegisterRequest newUser = new RegisterRequest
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
                SqlUserAccountRepository userAccountRepository =
                    new SqlUserAccountRepository(userContext);

                AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();

                RegisterHandler registerHandler = new RegisterHandler(
                    _cities,
                    userAccountRepository,
                    passwordHasher,
                    TimeProvider.System);

                // Act
                userId = await registerHandler.RegisterAsync(newUser);
            }

            // Retrieve the stored password hash from the database.
            await using (TravelDbContext queryContext = _databaseFixture.CreateContext())
            {
                SqlUserAccountRepository userAccountRepository =
                    new SqlUserAccountRepository(queryContext);

                var userInfo = await userAccountRepository.FindAsync(newUser.UserName);

                // Assert
                userInfo!.PasswordHash.Should().NotBe(password);
            }
        }
    }
}
