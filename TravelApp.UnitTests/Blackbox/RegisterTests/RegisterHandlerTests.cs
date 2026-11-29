using Microsoft.Extensions.Time.Testing;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.UnitTests.Blackbox.AccountTests
{
    public class RegisterHandlerTests
    {
        private const int CreatedUserId = 42;
        private const int CopenhagenId = 2618425;

        private readonly Mock<IExternalLocationsClient> _locations = new();
        private readonly Mock<IUserAccountRepository> _userAccounts = new();
        private readonly Mock<IAccountPasswordHasher> _passwords = new();
        private readonly FakeTimeProvider _clock =
            new(new DateTimeOffset(2026, 11, 29, 12, 0, 0, TimeSpan.Zero));
        private readonly RegisterHandler _registerHandler;

        public RegisterHandlerTests()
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

            _passwords
                .Setup(p => p.Hash(It.IsAny<string>()))
                .Returns("hashed");

            _userAccounts
                .Setup(u => u.CreateAsync(It.IsAny<NewAccount>()))
                .ReturnsAsync(new User { Id = CreatedUserId });

            var cities = new GetExternalCityAndCountryHandler(_locations.Object);

            _registerHandler = new RegisterHandler(cities, _userAccounts.Object, _passwords.Object, _clock);
        }

        //P5
        // valid partition: 4, 5, 17, 29, 30
        [Theory]
        [InlineData(4)]
        [InlineData(5)]
        [InlineData(17)]
        [InlineData(29)]
        [InlineData(30)]
        public async Task RegisterAsync_PasswordLengthValid_ReturnsUserId(int length)
        {
            var request = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = new string('a', length)
            };

            int id = await _registerHandler.RegisterAsync(request);

            Assert.Equal(CreatedUserId, id);
            _userAccounts.Verify(u => u.CreateAsync(It.IsAny<NewAccount>()), Times.Once);
        }

        //P5
        // valid partition: whitespace only
        [Theory]
        [InlineData(4)]
        [InlineData(5)]
        [InlineData(17)]
        [InlineData(29)]
        [InlineData(30)]
        public async Task RegisterAsync_WhitespaceOnlyPassword_ReturnsUserId(int length)
        {
            var request = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = new string(' ', length)
            };

            int id = await _registerHandler.RegisterAsync(request);

            Assert.Equal(CreatedUserId, id);
        }

        //P5
        // invalid partition: 0, 1, 2, 3, 31, 32, 50
        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(31)]
        [InlineData(32)]
        [InlineData(50)]
        public async Task RegisterAsync_PasswordLengthInvalid_ThrowsAndCreatesNoAccount(int length)
        {
            var request = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = new string('a', length)
            };

            await Assert.ThrowsAsync<TravelAppValidationException>(() => _registerHandler.RegisterAsync(request));

            _userAccounts.Verify(u => u.CreateAsync(It.IsAny<NewAccount>()), Times.Never);
        }

        //P5
        // invalid partition: null and empty string
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public async Task RegisterAsync_PasswordNullOrEmpty_ThrowsAndCreatesNoAccount(string? password)
        {
            var request = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = password!
            };

            await Assert.ThrowsAsync<TravelAppValidationException>(() => _registerHandler.RegisterAsync(request));

            _userAccounts.Verify(u => u.CreateAsync(It.IsAny<NewAccount>()), Times.Never);
        }

        // P6-T01-P6-T05:
        // valid partition: All valid characters
        [Theory]
        [InlineData("abcdef")]
        [InlineData("ABCDEF")]
        [InlineData("ÆØÅæøå")]
        [InlineData("123456")]
        [InlineData("!@#$%&_-🌍")]
        [InlineData("Travel App")]
        [InlineData("Abc123!")]
        public async Task RegisterAsync_PasswordWithAnyCharacterType_IsAccepted(string password)
        {
            var request = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = password
            };

            int id = await _registerHandler.RegisterAsync(request);

            Assert.Equal(CreatedUserId, id);
            _passwords.Verify(p => p.Hash(password), Times.Once);
        }
    }
}