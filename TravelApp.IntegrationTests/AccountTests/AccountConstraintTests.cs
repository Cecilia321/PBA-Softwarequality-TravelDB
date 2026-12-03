using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.RegisterTests;

[Collection("Database")]
public class AccountConstraintTests : IAsyncLifetime
{
    private const int CopenhagenId = 2618425;

    private readonly DatabaseFixture _db;
    private readonly GetExternalCityAndCountryHandler _cities;

    public AccountConstraintTests(DatabaseFixture db)
    {
        _db = db;

        // Only the external locations API is faked. Repository, hasher and database are real.
        Mock<IExternalLocationsClient> locations = new Mock<IExternalLocationsClient>();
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

        _cities = new GetExternalCityAndCountryHandler(locations.Object);
    }

    public async ValueTask InitializeAsync() => await _db.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    #region UQ_UserAccount_NormalizedUserName: Unique username

    [Fact]
    public async Task RegisterAsync_WhenUserNameAlreadyExists_ThrowsConflictAndStoresOnlyOneUser()
    {
        // Arrange: the first registration succeeds
        await using (var firstContext = _db.CreateContext())
        {
            SqlUserAccountRepository firstAccountRepository = new SqlUserAccountRepository(firstContext);
            AspNetPasswordHasher firstPasswordHasher = new AspNetPasswordHasher();
            RegisterHandler firstHandler = new RegisterHandler(_cities, firstAccountRepository, firstPasswordHasher, TimeProvider.System);

            await firstHandler.RegisterAsync(new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = "Abc123!"
            });
        }

        // Act: the second registration uses the same username (and a different password)
        await using (var secondContext = _db.CreateContext())
        {
            SqlUserAccountRepository secondAccountRepository = new SqlUserAccountRepository(secondContext);
            AspNetPasswordHasher secondPasswordHasher = new AspNetPasswordHasher();
            RegisterHandler secondHandler = new RegisterHandler(_cities, secondAccountRepository, secondPasswordHasher, TimeProvider.System);

            Func<Task> act = () => secondHandler.RegisterAsync(new RegisterRequest
            {
                FirstName = "Anna",
                LastName = "Hansen",
                Birthday = new DateOnly(1990, 1, 1),
                UserName = "anna123",
                ExternalCityId = CopenhagenId,
                Password = "Other456!"
            });

            // Assert
            await act.Should().ThrowAsync<TravelAppConflictException>();
        }

        // Verify that only one account was stored.
        await using var verifyContext = _db.CreateContext();

        int allAccounts = await verifyContext.UserAccounts.CountAsync(TestContext.Current.CancellationToken);

        allAccounts.Should().Be(1);
    }
    #endregion
}