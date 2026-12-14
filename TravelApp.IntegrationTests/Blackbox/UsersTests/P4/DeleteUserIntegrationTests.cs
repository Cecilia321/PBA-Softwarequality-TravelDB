using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Handlers.Users.DeleteUser;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.Blackbox.UsersTests.P4;

// P4-T01 - Delete a user without trips.
// P4-T02 - Delete a user with five trips.
// Black-box Testing - Equivalence Partitioning.
// Narrow Integration Testing - Database integration.
// Real repositories and SQL Server database.
// Current user is stubbed.
// Verifies cascade deletion and preservation of other users' data.

/// <summary>
/// P4-T01
/// P4-T02
/// </summary>
[Collection("Database")]
public class DeleteUserIntegrationTests : IAsyncLifetime
{
    private readonly DatabaseFixture _databaseFixture;

    public DeleteUserIntegrationTests(DatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;
    }

    // Reset the database before each test.
    public async ValueTask InitializeAsync()
    {
        await _databaseFixture.ResetAsync();
    }

    // Database contexts are disposed using await using.
    public ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }

    // Test case: P4-T01
    // Test level: Narrow Integration Test
    // Why: Vi bruger en rigtig database for at sikre, at brugerens profil og konto slettes korrekt.
    [Fact]
    public async Task DeleteUserAsync_WhenUserHasNoTrips_ShouldDeleteUserAndAccount()
    {
        // Arrange
        int userId;

        // Create a user using the real account repository.
        await using (TravelDbContext setupContext = _databaseFixture.CreateContext())
        {
            SqlUserAccountRepository accountRepository = new SqlUserAccountRepository(setupContext);

            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();

            // Provide location data without calling the external API.
            ImportedCityDTO homeCity = new ImportedCityDTO
            {
                ExternalCityId = 2618425,
                CityName = "Copenhagen",
                CountryCode = "DK",
                CountryName = "Denmark",
                ContinentName = "Europe"
            };

            NewAccount account = new NewAccount(
                FirstName: "Anna",
                LastName: "Jensen",
                Birthday: new DateOnly(2000, 5, 10),
                CreatedAt: new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Unspecified),
                HomeCity: homeCity,
                UserName: "Anna_Jensen",
                NormalizedUserName: "ANNA_JENSEN",
                PasswordHash: passwordHasher.Hash("Minpersonligkode")
            );

            User user = await accountRepository.CreateAsync(account);
            userId = user.Id;
        }

        // Simulate an authenticated user who is not an administrator.
        Mock<ICurrentUser> currentUser = new Mock<ICurrentUser>();

        currentUser.Setup(user => user.UserId).Returns(userId);
        currentUser.Setup(user => user.IsAdmin).Returns(false);

        // Create the real deletion handler and repository.
        await using (TravelDbContext context = _databaseFixture.CreateContext())
        {
            SqlUserRepository userRepository = new SqlUserRepository(context);
            DeleteUserHandler handler = new DeleteUserHandler(userRepository, currentUser.Object);

            // Act
            await handler.DeleteUserAsync(userId);
        }

        // Assert - read the persisted state using a new context.
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();

        bool userExists = await queryContext.Users
            .AnyAsync(user => user.Id == userId, TestContext.Current.CancellationToken);

        bool accountExists = await queryContext.UserAccounts
            .AnyAsync(account => account.TravelUserId == userId, TestContext.Current.CancellationToken);

        // Verify that both the profile and account were deleted.
        userExists.Should().BeFalse();
        accountExists.Should().BeFalse();
    }


    // Test case: P4-T02
    // Test level: Narrow Integration Test
    // Why: Vi bruger en rigtig database for at sikre, at brugerens profil, konto og rejser slettes,
    // uden at andre brugeres data slettes.
    [Fact]
    public async Task DeleteUserAsync_WhenUserHasFiveTrips_ShouldDeleteUserAndOwnTrips()
    {
        // Arrange
        int userId;
        int otherUserId;
        int otherTripId;

        await using (TravelDbContext setupContext = _databaseFixture.CreateContext())
        {
            SqlUserAccountRepository accountRepository = new SqlUserAccountRepository(setupContext);
            AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();

            // Provide location data without calling the external API.
            ImportedCityDTO homeCity = new ImportedCityDTO
            {
                ExternalCityId = 2618425,
                CityName = "Copenhagen",
                CountryCode = "DK",
                CountryName = "Denmark",
                ContinentName = "Europe"
            };

            // Create the user who will be deleted.
            NewAccount account = new NewAccount(
                FirstName: "Anna",
                LastName: "Jensen",
                Birthday: new DateOnly(2000, 5, 10),
                CreatedAt: new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Unspecified),
                HomeCity: homeCity,
                UserName: "Anna_Jensen",
                NormalizedUserName: "ANNA_JENSEN",
                PasswordHash: passwordHasher.Hash("Minpersonligkode")
            );

            User user = await accountRepository.CreateAsync(account);
            userId = user.Id;

            // Create another user whose data must remain unchanged.
            NewAccount otherAccount = new NewAccount(
                FirstName: "Emma",
                LastName: "Hansen",
                Birthday: new DateOnly(2001, 6, 15),
                CreatedAt: new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Unspecified),
                HomeCity: homeCity,
                UserName: "Emma_Hansen",
                NormalizedUserName: "EMMA_HANSEN",
                PasswordHash: passwordHasher.Hash("EnAndenKode")
            );

            User otherUser = await accountRepository.CreateAsync(otherAccount);
            otherUserId = otherUser.Id;

            // Use the real trip repository to create test trips.
            SqlTripRepository tripRepository = new SqlTripRepository(setupContext);

            CreateTripDTO trip = new CreateTripDTO
            {
                StartDate = new DateTime(2027, 1, 10, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2027, 1, 15, 0, 0, 0, DateTimeKind.Unspecified),
                Status = TripStatus.Planned,
                IsCompleted = false
            };

            // Create exactly five trips for the user being deleted.
            await tripRepository.CreateTripForUserAsync(trip, userId);
            await tripRepository.CreateTripForUserAsync(trip, userId);
            await tripRepository.CreateTripForUserAsync(trip, userId);
            await tripRepository.CreateTripForUserAsync(trip, userId);
            await tripRepository.CreateTripForUserAsync(trip, userId);

            // Create one trip belonging to another user.
            otherTripId = await tripRepository.CreateTripForUserAsync(trip, otherUserId);
        }

        // Simulate an authenticated user who deletes their own profile.
        Mock<ICurrentUser> currentUser = new Mock<ICurrentUser>();

        currentUser.Setup(user => user.UserId).Returns(userId);
        currentUser.Setup(user => user.IsAdmin).Returns(false);

        // Use a separate context for the deletion.
        await using (TravelDbContext context = _databaseFixture.CreateContext())
        {
            SqlUserRepository userRepository = new SqlUserRepository(context);

            DeleteUserHandler handler = new DeleteUserHandler(userRepository, currentUser.Object);

            // Act
            await handler.DeleteUserAsync(userId);
        }

        // Assert - read the persisted state using a new context.
        await using TravelDbContext queryContext = _databaseFixture.CreateContext();

        // Verify that the selected user was deleted.
        bool userExists = await queryContext.Users
            .AnyAsync(user => user.Id == userId, TestContext.Current.CancellationToken);
        userExists.Should().BeFalse();

        // Verify that the selected user's account was deleted.
        bool accountExists = await queryContext.UserAccounts
            .AnyAsync(account => account.TravelUserId == userId, TestContext.Current.CancellationToken);
        accountExists.Should().BeFalse();

        // Verify that all five of the user's trips were deleted.
        int remainingOwnTrips = await queryContext.Trips
            .CountAsync(trip => trip.UserId == userId, TestContext.Current.CancellationToken);
        remainingOwnTrips.Should().Be(0);

        // Verify that the other user's profile still exists.
        bool otherUserExists = await queryContext.Users
            .AnyAsync(user => user.Id == otherUserId, TestContext.Current.CancellationToken);
        otherUserExists.Should().BeTrue();

        // Verify that the other user's account still exists.
        bool otherAccountExists = await queryContext.UserAccounts
            .AnyAsync(account => account.TravelUserId == otherUserId,
                TestContext.Current.CancellationToken);
        otherAccountExists.Should().BeTrue();

        // Verify that the other user's trip still exists.
        bool otherTripExists = await queryContext.Trips
            .AnyAsync(trip => trip.Id == otherTripId && trip.UserId == otherUserId, TestContext.Current.CancellationToken);

        otherTripExists.Should().BeTrue();
    }
}