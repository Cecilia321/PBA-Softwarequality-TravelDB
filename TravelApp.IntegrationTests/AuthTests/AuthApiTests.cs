using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.Handlers.Accounts.Login;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;

namespace TravelApp.IntegrationTests.AuthTests;

[Collection("Database")]
public class AuthApiTests : IClassFixture<ApiFactory>, IAsyncLifetime
{
    private readonly DatabaseFixture _db;
    private readonly HttpClient _client;
    private int _annaId;

    public AuthApiTests(DatabaseFixture db, ApiFactory factory)
    {
        _db = db;

        // https because the session cookie is Secure; one client per test, so each test has its own cookies
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false,
            HandleCookies = true
        });
    }

    public async ValueTask InitializeAsync()
    {
        await _db.ResetAsync();

        // Every test starts with Anna123 registered through the real API
        HttpResponseMessage response = await _client.PostAsJsonAsync("api/auth/register", new RegisterRequest
        {
            FirstName = "Anna",
            LastName = "Hansen",
            Birthday = new DateOnly(1990, 1, 1),
            UserName = "Anna123",
            ExternalCityId = ApiFactory.CopenhagenId,
            Password = "Abc123!"
        });
        response.EnsureSuccessStatusCode();

        RegisterResponse? body = await response.Content.ReadFromJsonAsync<RegisterResponse>();
        _annaId = body!.UserId;
    }

    public ValueTask DisposeAsync()
    {
        _client.Dispose();
        return ValueTask.CompletedTask;
    }

    #region Login

    [Theory]
    [InlineData("Anna123")]
    [InlineData("  anna123  ")]
    public async Task Login_WithCorrectCredentials_Returns200AndTheUser(string userName)
    {
        HttpResponseMessage response = await _client.PostAsJsonAsync("api/auth/login", new LoginRequest
        {
            UserName = userName,
            Password = "Abc123!"
        });

        LoginResponse? body = await response.Content.ReadFromJsonAsync<LoginResponse>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        body.Should().BeEquivalentTo(new { UserId = _annaId, UserName = "Anna123" });
    }

    [Theory]
    [InlineData("Unknown", "Abc123!")]
    [InlineData("Anna123", "WrongPass1")]
    [InlineData("Anna123", "abc123!")]
    public async Task Login_WithWrongCredentials_Returns401(string userName, string password)
    {
        HttpResponseMessage response = await _client.PostAsJsonAsync("api/auth/login", new LoginRequest
        {
            UserName = userName,
            Password = password
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("", "Abc123!")]
    [InlineData("   ", "Abc123!")]
    [InlineData("Anna123", "")]
    public async Task Login_WithEmptyUserNameOrPassword_Returns400(string userName, string password)
    {
        HttpResponseMessage response = await _client.PostAsJsonAsync("api/auth/login", new LoginRequest
        {
            UserName = userName,
            Password = password
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_WhenAlreadyLoggedIn_Returns409()
    {
        HttpResponseMessage firstLogin = await _client.PostAsJsonAsync("api/auth/login", new LoginRequest
        {
            UserName = "Anna123",
            Password = "Abc123!"
        });
        firstLogin.EnsureSuccessStatusCode();

        HttpResponseMessage secondLogin = await _client.PostAsJsonAsync("api/auth/login", new LoginRequest
        {
            UserName = "Anna123",
            Password = "Abc123!"
        });

        secondLogin.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Me_WhenLoggedIn_ReturnsTheCurrentUser()
    {
        HttpResponseMessage login = await _client.PostAsJsonAsync("api/auth/login", new LoginRequest
        {
            UserName = "Anna123",
            Password = "Abc123!"
        });
        login.EnsureSuccessStatusCode();

        HttpResponseMessage response = await _client.GetAsync("api/auth/me");
        CurrentUserResponse? body = await response.Content.ReadFromJsonAsync<CurrentUserResponse>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        body.Should().BeEquivalentTo(new { UserId = _annaId, UserName = "Anna123" });
    }

    [Fact]
    public async Task Me_WhenNotLoggedIn_Returns401()
    {
        HttpResponseMessage response = await _client.GetAsync("api/auth/me");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion

    #region Logout

    [Fact]
    public async Task Logout_WhenLoggedIn_Returns204AndTheSessionEnds()
    {
        HttpResponseMessage login = await _client.PostAsJsonAsync("api/auth/login", new LoginRequest
        {
            UserName = "Anna123",
            Password = "Abc123!"
        });
        login.EnsureSuccessStatusCode();

        HttpResponseMessage meBefore = await _client.GetAsync("api/auth/me");

        HttpResponseMessage logout = await _client.PostAsync("api/auth/logout", null);

        HttpResponseMessage meAfter = await _client.GetAsync("api/auth/me");

        meBefore.StatusCode.Should().Be(HttpStatusCode.OK);
        logout.StatusCode.Should().Be(HttpStatusCode.NoContent);
        meAfter.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Logout_WhenNotLoggedIn_Returns401()
    {
        HttpResponseMessage response = await _client.PostAsync("api/auth/logout", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
    #endregion
}