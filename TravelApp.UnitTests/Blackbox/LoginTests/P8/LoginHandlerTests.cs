using FluentAssertions;
using Moq;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.Handlers.Accounts.Login;
using TravelApp.BusinessLogic.Interfaces;
using Xunit;

namespace TravelApp.UnitTests.Blackbox.LoginTests.P8;

public class LoginHandlerTests
{
    private const string UserName = "Anna123";
    private const string NormalizedUserName = "ANNA123";
    private const string Password = "Abc123!";

    // hashed once, because hashing is deliberately slow
    private static readonly IAccountPasswordHasher Hasher = new AspNetPasswordHasher();
    private static readonly string StoredHash = Hasher.Hash(Password);

    private readonly Mock<IUserAccountRepository> _userAccounts = new();
    private readonly LoginHandler _loginHandler;

    public LoginHandlerTests()
    {
        _userAccounts
            .Setup(u => u.FindAsync(NormalizedUserName))
            .ReturnsAsync(new LoginAccount(7, UserName, StoredHash, false));

        _loginHandler = new LoginHandler(_userAccounts.Object, Hasher);
    }

    // P8-T01 (positive): existing user + correct password
    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsUser()
    {
        //Arrange
        LoginRequest validRequest = new LoginRequest
        {
            UserName = UserName,
            Password = Password
        };

        //Act
        LoginResponse? validResponse = await _loginHandler.LoginAsync(validRequest);

        //Assert
        validResponse!.UserName.Should().Be(UserName);
    }

    // P8-T02 (negative): unknown username, empty username
    [Theory]
    [InlineData("Unknown")]
    [InlineData("")]
    [InlineData("   ")]
    public async Task LoginAsync_InvalidUserName_ReturnsNull(string userName)
    {
        //Arrange
        LoginRequest invalidUserNameRequest = new LoginRequest
        {
            UserName = userName,
            Password = Password
        };

        //Act
        LoginResponse? invalidResponse = await _loginHandler.LoginAsync(invalidUserNameRequest);

        //Assert
        invalidResponse.Should().BeNull();
    }

    // P8-T03 (negative): existing user + wrong password, empty password
    [Theory]
    [InlineData("WrongPass1")]
    [InlineData("")]
    public async Task LoginAsync_InvalidPassword_ReturnsNull(string password)
    {
        //Arrange
        LoginRequest invalidPasswordRequest = new LoginRequest
        {
            UserName = UserName,
            Password = password
        };

        //Act
        LoginResponse? invalidResponse = await _loginHandler.LoginAsync(invalidPasswordRequest);

        //Assert
        invalidResponse.Should().BeNull();
    }
}