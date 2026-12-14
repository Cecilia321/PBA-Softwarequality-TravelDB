using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using Moq;
using TravelApp.BusinessLogic.Auth.IAccountPasswordHasher.cs;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;
using TravelApp.BusinessLogic.Handlers.ExternalLocations.GetExternalCityAndCountry;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.ExternalApiInterfaces;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.UnitTests.Whitebox.RegisterTests.WB04;

/// <summary>
/// WB04-S1: Registration with a future birthday.
/// WB04-S2: Trimming and normalization of a username containing whitespace and mixed case.
/// </summary>
public class RegisterHandlerTests
{
    private readonly Mock<IUserAccountRepository> _userAccountsMock;
    private readonly Mock<IAccountPasswordHasher> _passwordsStub;
    private readonly Mock<IExternalLocationsClient> _locationsStub;
    private readonly FakeTimeProvider _clock;
    private readonly RegisterHandler _handler;

    public RegisterHandlerTests()
    {
        _userAccountsMock = new Mock<IUserAccountRepository>();
        _passwordsStub = new Mock<IAccountPasswordHasher>();
        _locationsStub = new Mock<IExternalLocationsClient>();

        DateTimeOffset fixedTime = new DateTimeOffset(2026, 12, 3, 0, 0, 0, TimeSpan.Zero);
        _clock = new FakeTimeProvider(fixedTime);

        GetExternalCityAndCountryHandler citiesHandler = new GetExternalCityAndCountryHandler(_locationsStub.Object);

        _handler = new RegisterHandler(citiesHandler, _userAccountsMock.Object, _passwordsStub.Object, _clock);
    }

    // Test case: ......... WB04-S1
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Fake (TimeProvider), uopsatte Moq-doubles
    // Why: ............... Registrering må ikke acceptere en fødselsdato i fremtiden. Tilgangen er Classical.
    [Fact]
    public async Task RegisterAsync_WhenBirthdayIsInFuture_ShouldThrowTravelAppValidationException()
    {
        // Arrange
        DateOnly currentDate = DateOnly.FromDateTime(_clock.GetUtcNow().UtcDateTime);
        DateOnly futureBirthday = currentDate.AddDays(1);

        RegisterRequest request = new RegisterRequest
        {
            Birthday = futureBirthday
        };

        // Act
        Func<Task> act = () => _handler.RegisterAsync(request);

        // Assert
        await act.Should().ThrowExactlyAsync<TravelAppValidationException>();
    }

    // Test case: ......... WB04-S2
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. London-inspireret
    // Verification: ...... Interaction-based
    // Test Doubles: ...... Mock (UserAccountRepository), Stubs (PasswordHasher, ExternalLocationsClient), Fake (TimeProvider)
    // Why: ............... Verificerer, at brugernavnet trimmes og normaliseres, inden det sendes til repository for lagring. Tilgangen er London-inspireret.
    [Fact]
    public async Task RegisterAsync_WhenUserNameContainsWhitespaceAndMixedCase_ShouldTrimAndNormalizeUserName()
    {
        // Arrange
        int externalCityId = 101;

        string expectedUserName = "TravelUser";
        string expectedNormalizedUserName = "TRAVELUSER";

        DateOnly currentDate = DateOnly.FromDateTime(_clock.GetUtcNow().UtcDateTime);
        DateOnly birthday = currentDate.AddYears(-25);

        ExternalCityDTO city = new ExternalCityDTO
        {
            ExternalCityId = externalCityId,
            Name = "Copenhagen",
            CountryCode = "DK"
        };

        ExternalCountryDTO country = new ExternalCountryDTO
        {
            Alpha2Code = "DK",
            Name = "Denmark",
            Region = "Europe",
            Subregion = "Northern Europe"
        };

        RegisterRequest request = new RegisterRequest
        {
            FirstName = "John",
            LastName = "Doe",
            Birthday = birthday,
            UserName = "  TravelUser  ",
            Password = "Password123!",
            ExternalCityId = externalCityId
        };

        User createdUser = new User
        {
            Id = 15
        };

        _locationsStub.Setup(locations => locations.GetCityByIdAsync(externalCityId)).ReturnsAsync(city);
        _locationsStub.Setup(locations => locations.GetCountryByCodeAsync(city.CountryCode)).ReturnsAsync(country);
        _passwordsStub.Setup(passwords => passwords.Hash(request.Password)).Returns("HashedPassword");
        _userAccountsMock.Setup(accounts => accounts.CreateAsync(It.IsAny<NewAccount>())).ReturnsAsync(createdUser);

        // Act
        await _handler.RegisterAsync(request);

        // Assert
        _userAccountsMock.Verify(accounts => accounts.CreateAsync(
            It.Is<NewAccount>(account =>
                account.UserName == expectedUserName &&
                account.NormalizedUserName == expectedNormalizedUserName)),
            Times.Once());
    }
}