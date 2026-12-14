using FluentAssertions;
using Moq;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.Auth.IAccountPasswordHasher.cs;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Accounts.Login;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.UnitTests.Blackbox.LoginTests.P8;

// P8-T01, P8-T02 and P8-T04
// Black-box testing - Equivalence Partitioning.
// Classical Approach.
// Repository is stubbed, while the real PasswordHasher is used.

/// <summary>
/// P8-T01 (Unit Test and Postman)
/// P8-T02
/// P8-T03 (Postman)
/// P8-T04
/// P8-T05 (Postman)
/// P8-T06 (Postman)
/// </summary>
public class LoginHandlerTests
{
    private const string UserName = "Anna123";
    private const string NormalizedUserName = "ANNA123";
    private const string Password = "Abc123!";

    private static readonly LoginResponse ExpectedResponse = new()
    {
        UserId = 7,
        UserName = UserName,
        IsAdmin = false
    };

    // Hashed once, because hashing is deliberately slow
    private static readonly IAccountPasswordHasher Hasher = new AspNetPasswordHasher();
    private static readonly string StoredHash = Hasher.Hash(Password);

    private readonly Mock<IUserAccountRepository> _userAccountsStub = new();
    private readonly LoginHandler _loginHandler;


    // Common setup - executed before each test
    public LoginHandlerTests()
    {
        LoginAccount account = new LoginAccount(7, UserName, StoredHash, false);

        // Stub
        _userAccountsStub
            .Setup(user => user.FindAsync(NormalizedUserName))
            .ReturnsAsync(account);

        // System Under Test (SUT)
        _loginHandler = new LoginHandler(_userAccountsStub.Object, Hasher);
    }

    // P8-T01 - Positive: existing user + correct password
    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsUser()
    {
        // Arrange
        LoginRequest validRequest = new LoginRequest
        {
            UserName = UserName,
            Password = Password
        };

        // Act
        LoginResponse validResponse = await _loginHandler.LoginAsync(validRequest);

        // Assert
        validResponse.Should().BeEquivalentTo(ExpectedResponse);
    }

    // P8-T02 - Negative: unknown username
    [Fact]
    public async Task LoginAsync_UnknownUserName_ThrowsUnauthorized()
    {
        // Arrange
        LoginRequest invalidUserNameRequest = new LoginRequest
        {
            UserName = "Unknown",
            Password = Password
        };

        // Act
        Func<Task> act = () => _loginHandler.LoginAsync(invalidUserNameRequest);

        // Assert
        await act.Should().ThrowAsync<TravelAppUnauthorizedException>();
    }

    // P8-T04 - Negative: existing user + wrong password
    [Fact]
    public async Task LoginAsync_InvalidPassword_ThrowsUnauthorized()
    {
        // Arrange
        LoginRequest invalidPasswordRequest = new LoginRequest
        {
            UserName = UserName,
            Password = "WrongPass1"
        };

        // Act
        Func<Task> act = () => _loginHandler.LoginAsync(invalidPasswordRequest);

        // Assert
        await act.Should().ThrowAsync<TravelAppUnauthorizedException>();
    }

    // P8-T03 - Negative: empty username (handler validation, parity with Register)
    [Fact]
    public async Task LoginAsync_EmptyUserName_ThrowsValidation()
    {
        // Arrange
        LoginRequest request = new LoginRequest
        {
            UserName = "   ",
            Password = Password
        };

        // Act
        Func<Task> act = () => _loginHandler.LoginAsync(request);

        // Assert
        await act.Should().ThrowAsync<TravelAppValidationException>();
    }
}