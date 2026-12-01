using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using Moq;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.UnitTests.Blackbox.RegisterTests
{
    public class RegisterHandlerPasswordsTests
    {
        private const int CopenhagenId = 2618425;
        private const int CreatedUserId = 42;

        private readonly Mock<IExternalLocationsClient> _locations = new();
        private readonly Mock<IUserAccountRepository> _userAccounts = new();
        private readonly IAccountPasswordHasher _hasher = new AspNetPasswordHasher();
        private readonly FakeTimeProvider _clock =
            new(new DateTimeOffset(2026, 11, 29, 12, 0, 0, TimeSpan.Zero));
        private readonly RegisterHandler _registerHandler;
        private NewAccount _stored;

        public RegisterHandlerPasswordsTests()
        {
            _locations
                .Setup(c => c.GetCityByIdAsync(CopenhagenId))
                .ReturnsAsync(new ExternalCityDTO
                {
                    ExternalCityId = CopenhagenId,
                    Name = "Copenhagen",
                    CountryCode = "DK"
                });

            _locations
                .Setup(c => c.GetCountryByCodeAsync("DK"))
                .ReturnsAsync(new ExternalCountryDTO
                {
                    Alpha2Code = "DK",
                    Name = "Denmark",
                    Region = "Europe",
                    Subregion = "Northern Europe"
                });

            _userAccounts
                .Setup(u => u.CreateAsync(It.IsAny<NewAccount>()))
                .Callback<NewAccount>(a => _stored = a)
                .ReturnsAsync(new User { Id = CreatedUserId });

            var cities = new GetExternalCityAndCountryHandler(_locations.Object);

            _registerHandler = new RegisterHandler(cities, _userAccounts.Object, _hasher, _clock);
        }

        // P7-T01
        // valid partition: read the stored value and verify it is a hash of the password
        [Fact]
        public async Task RegisterAsync_StoredValue_IsSecureHashOfPassword()
        {
            //Arrange
            const string password = "Abc123!";

            RegisterRequest newAccount = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = password
            };

            //Act
            await _registerHandler.RegisterAsync(newAccount);
            bool isValid = _hasher.Verify(_stored.PasswordHash, password);

            //Assert
            isValid.Should().BeTrue();
        }

        // P7-T02
        // invalid partition: the stored value does not match the password.
        [Fact]
        public async Task RegisterAsync_StoredValue_IsNotPlainTextPassword()
        {
            //Arrange
            const string password = "Abc123!";

            RegisterRequest newAccount = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = password
            };

            //Act
            await _registerHandler.RegisterAsync(newAccount);
            bool isNotPlainText = _stored.PasswordHash != password;

            //Assert
            isNotPlainText.Should().BeTrue();
        }
    }
}