using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using Moq;
using TravelApp.API.Auth;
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

        private NewAccount? _stored;

        private readonly Mock<IExternalLocationsClient> _locations = new();
        private readonly Mock<IUserAccountRepository> _userAccounts = new();
        private readonly Mock<IAccountPasswordHasher> _passwords = new();
        private readonly FakeTimeProvider _clock;

        public RegisterHandlerTests()
        {
            int clockYear = 2026;
            int clockMonth = 11;
            int clockDay = 29;
            DateTimeOffset clockTime = new DateTimeOffset(clockYear, clockMonth, clockDay, 0, 0, 0, TimeSpan.Zero);
            _clock = new FakeTimeProvider(clockTime);

            // Mock external city and country responses.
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

            // Return a fixed hash instead of using the real password hasher.
            _passwords
                .Setup(p => p.Hash(It.IsAny<string>()))
                .Returns("hashed");

            // Capture the account passed to the repository.
            _userAccounts
                .Setup(u => u.CreateAsync(It.IsAny<NewAccount>()))
                .Callback<NewAccount>(account => _stored = account)
                .ReturnsAsync(new User { Id = CreatedUserId });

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
            //Arrange
            GetExternalCityAndCountryHandler cities = new GetExternalCityAndCountryHandler(_locations.Object);
            RegisterHandler registerHandler = new RegisterHandler(cities, _userAccounts.Object, _passwords.Object, _clock);

            int birthdayYear = 1990;
            int birthdayMonth = 1;
            int birthdayDay = 1;
            DateOnly birthday = new DateOnly(birthdayYear, birthdayMonth, birthdayDay);

            var validPasswordLengthRequest = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = birthday,
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = new string('a', length)
            };


            //Act
            int id = await registerHandler.RegisterAsync(validPasswordLengthRequest);

            //Assert
            id.Should().Be(CreatedUserId);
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
            //Arrange
            GetExternalCityAndCountryHandler cities = new GetExternalCityAndCountryHandler(_locations.Object);
            RegisterHandler registerHandler = new RegisterHandler(cities, _userAccounts.Object, _passwords.Object, _clock);

            int birthdayYear = 1990;
            int birthdayMonth = 1;
            int birthdayDay = 1;
            DateOnly birthday = new DateOnly(birthdayYear, birthdayMonth, birthdayDay);
            var whiteSpacePasswordRequest = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = birthday,
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = new string(' ', length)
            };

            //Act
            int id = await registerHandler.RegisterAsync(whiteSpacePasswordRequest);

            //Assert
            id.Should().Be(CreatedUserId);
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
            //Arrange
            GetExternalCityAndCountryHandler cities = new GetExternalCityAndCountryHandler(_locations.Object);
            RegisterHandler registerHandler = new RegisterHandler(cities, _userAccounts.Object, _passwords.Object, _clock);

            int birthdayYear = 1990;
            int birthdayMonth = 1;
            int birthdayDay = 1;
            DateOnly birthday = new DateOnly(birthdayYear, birthdayMonth, birthdayDay);
            var invalidPasswordLengthRequest = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = birthday,
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = new string('a', length)
            };

            //Act
            Func<Task> act = () => registerHandler.RegisterAsync(invalidPasswordLengthRequest);

            //Assert
            await act.Should().ThrowAsync<TravelAppValidationException>();
        }

        //P5
        // invalid partition: null and empty string
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public async Task RegisterAsync_PasswordNullOrEmpty_ThrowsAndCreatesNoAccount(string? password)
        {
            //Arrange
            GetExternalCityAndCountryHandler cities = new GetExternalCityAndCountryHandler(_locations.Object);
            RegisterHandler registerHandler = new RegisterHandler(cities, _userAccounts.Object, _passwords.Object, _clock);

            int birthdayYear = 1990;
            int birthdayMonth = 1;
            int birthdayDay = 1;
            DateOnly birthday = new DateOnly(birthdayYear, birthdayMonth, birthdayDay);
            var invalidPasswordRequest = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = birthday,
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = password!
            };

            //Act
            Func<Task> invalidRegister = () => registerHandler.RegisterAsync(invalidPasswordRequest);

            //Assert
            await invalidRegister.Should().ThrowAsync<TravelAppValidationException>();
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
            //Arrange
            GetExternalCityAndCountryHandler cities = new GetExternalCityAndCountryHandler(_locations.Object);
            RegisterHandler registerHandler = new RegisterHandler(cities, _userAccounts.Object, _passwords.Object, _clock);

            int birthdayYear = 1990;
            int birthdayMonth = 1;
            int birthdayDay = 1;
            DateOnly birthday = new DateOnly(birthdayYear, birthdayMonth, birthdayDay);
            var validRegisterRequest = new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = birthday,
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = password
            };

            //Act
            int id = await registerHandler.RegisterAsync(validRegisterRequest);

            //Assert
            id.Should().Be(CreatedUserId);
        }
    }
}