using FluentAssertions;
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

namespace TravelApp.UnitTests.Whitebox.AccountsTests.WB03;

public class RegisterHandlerTests
{
    private const int ExternalCityId = 101;

    // Test doubles replace external dependencies
    private readonly Mock<IUserAccountRepository> _userAccountsStub = new();
    private readonly Mock<IAccountPasswordHasher> _passwordsStub = new();
    private readonly Mock<IExternalLocationsClient> _locationsStub = new();

    private readonly FakeTimeProvider _clock = new(
    new DateTimeOffset(2026, 12, 3, 0, 0, 0, TimeSpan.Zero));
    private readonly RegisterHandler _handler;

    // Common setup - executed before each test
    public RegisterHandlerTests()
    {
        // Simulates an existing city returned by the external API
        _locationsStub
            .Setup(locations => locations.GetCityByIdAsync(ExternalCityId))
            .ReturnsAsync(new ExternalCityDTO
            {
                ExternalCityId = ExternalCityId,
                Name = "Copenhagen",
                CountryCode = "DK"
            });

        // Simulates an existing country returned by the external API
        _locationsStub
            .Setup(locations => locations.GetCountryByCodeAsync("DK"))
            .ReturnsAsync(new ExternalCountryDTO
            {
                Alpha2Code = "DK",
                Name = "Denmark",
                Region = "Europe"
            });

        // Uses the real handler without connecting to the external API
        GetExternalCityAndCountryHandler cities =
            new GetExternalCityAndCountryHandler(_locationsStub.Object);

        // Fixed date makes the tests independent of the system clock
        FakeTimeProvider clock = new(
            new DateTimeOffset(2026, 12, 3, 0, 0, 0, TimeSpan.Zero));

        // System Under Test (SUT)
        _handler = new RegisterHandler(
            cities,
            _userAccountsStub.Object,
            _passwordsStub.Object,
            clock);
    }

    // WB04-S1 - Missing birthday.
    // Classical approach, verifies observable behaviour.
    [Fact]
    public async Task RegisterAsync_WhenBirthdayIsMissing_ThrowsValidationException()
    {
        // Arrange
        RegisterRequest request = new()
        {
            Birthday = null
        };

        // Act
        Func<Task> act = () => _handler.RegisterAsync(request);

        // Assert
        await act.Should().ThrowExactlyAsync<TravelAppValidationException>();
    }

    // WB04-S2 - Future birthday.
    // Classical approach, verifies observable behaviour.
    [Fact]
    public async Task RegisterAsync_WhenBirthdayIsInFuture_ThrowsValidationException()
    {
        // Arrange
        RegisterRequest request = new()
        {
            Birthday = DateOnly.FromDateTime(_clock.GetUtcNow().UtcDateTime)
                .AddDays(1)
        };

        // Act
        Func<Task> act = () => _handler.RegisterAsync(request);

        // Assert
        await act.Should().ThrowExactlyAsync<TravelAppValidationException>();
    }

    // WB04-S3 - Username normalization
    // Closer to London approach, verifies interaction with a mocked dependency.
    [Fact]
    public async Task RegisterAsync_WhenUserNameContainsWhitespaceAndMixedCase_NormalizesUserName()
    {
        // Arrange
        RegisterRequest request = new()
        {
            FirstName = "John",
            LastName = "Doe",
            Birthday = DateOnly.FromDateTime(_clock.GetUtcNow().UtcDateTime)
                .AddYears(-25),
            UserName = "  TravelUser  ",
            Password = "Password123!",
            ExternalCityId = ExternalCityId
        };

        var expected = new
        {
            UserName = "TravelUser",
            NormalizedUserName = "TRAVELUSER"
        };

        NewAccount? actual = null;

        // Simulates password hashing
        _passwordsStub
            .Setup(passwords => passwords.Hash(request.Password))
            .Returns("HashedPassword");

        // Captures the account passed to the mocked repository
        _userAccountsStub
            .Setup(accounts => accounts.CreateAsync(It.IsAny<NewAccount>()))
            .Callback<NewAccount>(account => actual = account)
            .ReturnsAsync(new User { Id = 15 });

        // Act
        await _handler.RegisterAsync(request);

        // Assert
        actual.Should().BeEquivalentTo(expected);
    }
}