using FluentAssertions;
using Moq;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Handlers.Trips.DeleteTrip;
using TravelApp.BusinessLogic.Handlers.Trips.GetTrip;
using TravelApp.BusinessLogic.Handlers.Trips.TripCity;
using TravelApp.BusinessLogic.Handlers.Trips.UpdateTrip;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.TripTests
{
    [Collection("Database")]
    public class TripOwnershipTests : IAsyncLifetime
    {
        private const int CopenhagenId = 2618425;

        private readonly DatabaseFixture _db;
        private readonly GetExternalCityAndCountryHandler _cities;
        private readonly Mock<ICurrentUser> _currentUser = new();

        public TripOwnershipTests(DatabaseFixture db)
        {
            _db = db;

            // Mock external locations API
            Mock<IExternalLocationsClient> locations =
                new Mock<IExternalLocationsClient>();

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


        #region Trip retrieval ownership

        [Fact]
        public async Task GetTripAsync_WhenUserOwnsTrip_ReturnsTrip()
        {
            // Arrange - Create user
            int userId;

            await using (var userContext = _db.CreateContext())
            {
                var registerHandler = new RegisterHandler(
                    _cities,
                    new SqlUserAccountRepository(userContext),
                    new AspNetPasswordHasher(),
                    TimeProvider.System);

                userId = await registerHandler.RegisterAsync(new RegisterRequest
                {
                    FirstName = "Anna",
                    LastName = "Hansen",
                    Birthday = new DateOnly(1990, 1, 1),
                    UserName = "anna123",
                    ExternalCityId = CopenhagenId,
                    Password = "Abc123!"
                });
            }

            // Set authenticated user
            _currentUser
                .Setup(user => user.UserId)
                .Returns(userId);

            // Create trip belonging to the user
            int tripId;

            await using (var tripContext = _db.CreateContext())
            {
                var tripRepository = new SqlTripRepository(tripContext);

                tripId = await tripRepository.CreateTripForUserAsync(
                    new CreateTripDTO
                    {
                        IsCompleted = false,
                        Status = TripStatus.Planned
                    }, userId);
            }

            // Create handler
            await using var queryContext = _db.CreateContext();

            var repository = new SqlTripRepository(queryContext);

            var handler = new GetTripHandler(repository, _currentUser.Object);

            // Act
            GetTripResponse actualTrip = await handler.GetTripAsync(tripId);

            // Assert
            actualTrip.Id.Should().Be(tripId);
        }


        [Fact]
        public async Task GetTripAsync_WhenUserDoesNotOwnTrip_ThrowsException()
        {
            // Arrange - Create two users
            int ownerId;
            int otherUserId;

            await using (var userContext = _db.CreateContext())
            {
                var registerHandler = new RegisterHandler(
                    _cities,
                    new SqlUserAccountRepository(userContext),
                    new AspNetPasswordHasher(),
                    TimeProvider.System);

                ownerId = await registerHandler.RegisterAsync(new RegisterRequest
                {
                    FirstName = "Anna",
                    LastName = "Hansen",
                    Birthday = new DateOnly(1990, 1, 1),
                    UserName = "anna123",
                    ExternalCityId = CopenhagenId,
                    Password = "Abc123!"
                });

                otherUserId = await registerHandler.RegisterAsync(new RegisterRequest
                {
                    FirstName = "Peter",
                    LastName = "Jensen",
                    Birthday = new DateOnly(1992, 1, 1),
                    UserName = "peter123",
                    ExternalCityId = CopenhagenId,
                    Password = "Abc123!"
                });
            }

            // Set authenticated user to someone other than the owner
            _currentUser
                .Setup(user => user.UserId)
                .Returns(otherUserId);

            // Create trip belonging to the owner
            int tripId;

            await using (var tripContext = _db.CreateContext())
            {
                var tripRepository = new SqlTripRepository(tripContext);

                tripId = await tripRepository.CreateTripForUserAsync(
                    new CreateTripDTO
                    {
                        IsCompleted = false,
                        Status = TripStatus.Planned
                    }, ownerId);
            }

            // Create handler
            await using var queryContext = _db.CreateContext();

            var repository = new SqlTripRepository(queryContext);

            var handler = new GetTripHandler(repository, _currentUser.Object);

            // Act
            Func<Task> act = async () => await handler.GetTripAsync(tripId);

            // Assert
            await act.Should().ThrowAsync<TravelAppForbiddenException>();
        }

        #endregion


        #region Trip update ownership

        [Fact]
        public async Task UpdateTripAsync_WhenUserOwnsTrip_UpdatesTrip()
        {
            // Arrange - Create user
            int userId;

            await using (var userContext = _db.CreateContext())
            {
                var registerHandler = new RegisterHandler(
                    _cities,
                    new SqlUserAccountRepository(userContext),
                    new AspNetPasswordHasher(),
                    TimeProvider.System);

                userId = await registerHandler.RegisterAsync(new RegisterRequest
                {
                    FirstName = "Anna",
                    LastName = "Hansen",
                    Birthday = new DateOnly(1990, 1, 1),
                    UserName = "anna123",
                    ExternalCityId = CopenhagenId,
                    Password = "Abc123!"
                });
            }

            // Set authenticated user
            _currentUser
                .Setup(user => user.UserId)
                .Returns(userId);

            // Create trip belonging to the user
            int tripId;

            await using (var tripContext = _db.CreateContext())
            {
                var tripRepository = new SqlTripRepository(tripContext);

                tripId = await tripRepository.CreateTripForUserAsync(
                    new CreateTripDTO
                    {
                        StartDate = new DateTime(2027, 7, 1),
                        EndDate = new DateTime(2027, 7, 31),
                        IsCompleted = false,
                        Status = TripStatus.Planned
                    }, userId);
            }

            // Act - Update trip
            await using (var updateContext = _db.CreateContext())
            {
                var tripRepository = new SqlTripRepository(updateContext);

                var handler = new UpdateTripHandler(
                    tripRepository,
                    _currentUser.Object);

                await handler.UpdateTripAsync(tripId, new UpdateTripRequest
                {
                    Status = TripStatus.Started
                });
            }

            // Assert - Verify changes
            await using (var verifyContext = _db.CreateContext())
            {
                var repository = new SqlTripRepository(verifyContext);

                var actualTrip = await repository.GetDetailsAsync(tripId);

                actualTrip!.Status.Should().Be(TripStatus.Started);
            }
        }

        [Fact]
        public async Task UpdateTripAsync_WhenUserDoesNotOwnTrip_ThrowsException()
        {
            // Arrange - Create two users
            int ownerId;
            int otherUserId;

            await using (var userContext = _db.CreateContext())
            {
                var registerHandler = new RegisterHandler(
                    _cities,
                    new SqlUserAccountRepository(userContext),
                    new AspNetPasswordHasher(),
                    TimeProvider.System);

                ownerId = await registerHandler.RegisterAsync(new RegisterRequest
                {
                    FirstName = "Anna",
                    LastName = "Hansen",
                    Birthday = new DateOnly(1990, 1, 1),
                    UserName = "anna123",
                    ExternalCityId = CopenhagenId,
                    Password = "Abc123!"
                });

                otherUserId = await registerHandler.RegisterAsync(new RegisterRequest
                {
                    FirstName = "Peter",
                    LastName = "Jensen",
                    Birthday = new DateOnly(1992, 1, 1),
                    UserName = "peter123",
                    ExternalCityId = CopenhagenId,
                    Password = "Abc123!"
                });
            }

            // Set authenticated user to someone other than the owner
            _currentUser
                .Setup(user => user.UserId)
                .Returns(otherUserId);

            // Create trip belonging to the owner
            int tripId;

            await using (var tripContext = _db.CreateContext())
            {
                var tripRepository = new SqlTripRepository(tripContext);

                tripId = await tripRepository.CreateTripForUserAsync(
                    new CreateTripDTO
                    {
                        StartDate = new DateTime(2027, 7, 1),
                        EndDate = new DateTime(2027, 7, 31),
                        IsCompleted = false,
                        Status = TripStatus.Planned
                    }, ownerId);
            }

            // Act - Update trip
            await using (var updateContext = _db.CreateContext())
            {
                var tripRepository = new SqlTripRepository(updateContext);

                var handler = new UpdateTripHandler(
                    tripRepository,
                    _currentUser.Object);

                Func<Task> act = () => handler.UpdateTripAsync(tripId, new UpdateTripRequest
                {
                    Status = TripStatus.Started
                });

                // Assert
                await act.Should().ThrowAsync<TravelAppForbiddenException>();
            }
        }

        #endregion


        #region Trip deletion ownership

        [Fact]
        public async Task DeleteTripAsync_WhenUserOwnsTrip_DeletesTrip()
        {
            // Arrange - Create user
            int userId;

            await using (var userContext = _db.CreateContext())
            {
                var registerHandler = new RegisterHandler(
                    _cities,
                    new SqlUserAccountRepository(userContext),
                    new AspNetPasswordHasher(),
                    TimeProvider.System);

                userId = await registerHandler.RegisterAsync(new RegisterRequest
                {
                    FirstName = "Anna",
                    LastName = "Hansen",
                    Birthday = new DateOnly(1990, 1, 1),
                    UserName = "anna123",
                    ExternalCityId = CopenhagenId,
                    Password = "Abc123!"
                });
            }

            // Set authenticated user
            _currentUser
                .Setup(user => user.UserId)
                .Returns(userId);

            // Create trip belonging to the user
            int tripId;

            await using (var tripContext = _db.CreateContext())
            {
                var tripRepository = new SqlTripRepository(tripContext);

                tripId = await tripRepository.CreateTripForUserAsync(
                    new CreateTripDTO
                    {
                        StartDate = new DateTime(2027, 7, 1),
                        EndDate = new DateTime(2027, 7, 31),
                        IsCompleted = false,
                        Status = TripStatus.Planned
                    }, userId);
            }

            // Act - Delete trip
            await using (var deleteContext = _db.CreateContext())
            {
                var tripRepository = new SqlTripRepository(deleteContext);

                var handler = new DeleteTripHandler(
                    tripRepository,
                    _currentUser.Object);

                await handler.DeleteTripAsync(tripId);
            }

            // Assert - Verify deletion
            await using (var verifyContext = _db.CreateContext())
            {
                var repository = new SqlTripRepository(verifyContext);

                var result = await repository.GetDetailsAsync(tripId);

                result.Should().BeNull();
            }
        }

        [Fact]
        public async Task DeleteTripAsync_WhenUserDoesNotOwnTrip_ThrowsException()
        {
            // Arrange - Create two users
            int ownerId;
            int otherUserId;

            await using (var userContext = _db.CreateContext())
            {
                var registerHandler = new RegisterHandler(
                    _cities,
                    new SqlUserAccountRepository(userContext),
                    new AspNetPasswordHasher(),
                    TimeProvider.System);

                ownerId = await registerHandler.RegisterAsync(new RegisterRequest
                {
                    FirstName = "Anna",
                    LastName = "Hansen",
                    Birthday = new DateOnly(1990, 1, 1),
                    UserName = "anna123",
                    ExternalCityId = CopenhagenId,
                    Password = "Abc123!"
                });

                otherUserId = await registerHandler.RegisterAsync(new RegisterRequest
                {
                    FirstName = "Peter",
                    LastName = "Jensen",
                    Birthday = new DateOnly(1992, 1, 1),
                    UserName = "peter123",
                    ExternalCityId = CopenhagenId,
                    Password = "Abc123!"
                });
            }

            // Set authenticated user to someone other than the owner
            _currentUser
                .Setup(user => user.UserId)
                .Returns(otherUserId);

            // Create trip belonging to the owner
            int tripId;

            await using (var tripContext = _db.CreateContext())
            {
                var tripRepository = new SqlTripRepository(tripContext);

                tripId = await tripRepository.CreateTripForUserAsync(
                    new CreateTripDTO
                    {
                        StartDate = new DateTime(2027, 7, 1),
                        EndDate = new DateTime(2027, 7, 31),
                        IsCompleted = false,
                        Status = TripStatus.Planned
                    }, ownerId);
            }

            // Act - Update trip
            await using (var deleteContext = _db.CreateContext())
            {
                var tripRepository = new SqlTripRepository(deleteContext);

                var handler = new DeleteTripHandler(
                    tripRepository,
                    _currentUser.Object);

                Func<Task> act = () => handler.DeleteTripAsync(tripId);

                // Assert
                await act.Should().ThrowAsync<TravelAppForbiddenException>();
            }
        }

        #endregion


        #region Adding cities to trips ownership

        [Fact]
        public async Task AddCityToTripAsync_WhenUserOwnsTrip_AddsCity()
        {
            // Arrange - Create user
            int userId;

            await using (var userContext = _db.CreateContext())
            {
                var registerHandler = new RegisterHandler(
                    _cities,
                    new SqlUserAccountRepository(userContext),
                    new AspNetPasswordHasher(),
                    TimeProvider.System);

                userId = await registerHandler.RegisterAsync(new RegisterRequest
                {
                    FirstName = "Anna",
                    LastName = "Hansen",
                    Birthday = new DateOnly(1990, 1, 1),
                    UserName = "anna123",
                    ExternalCityId = CopenhagenId,
                    Password = "Abc123!"
                });
            }

            // Set authenticated user
            _currentUser
                .Setup(user => user.UserId)
                .Returns(userId);

            // Create trip belonging to the user
            int tripId;

            await using (var tripContext = _db.CreateContext())
            {
                var tripRepository = new SqlTripRepository(tripContext);

                tripId = await tripRepository.CreateTripForUserAsync(
                    new CreateTripDTO
                    {
                        StartDate = new DateTime(2027, 7, 1),
                        EndDate = new DateTime(2027, 7, 31),
                        IsCompleted = false,
                        Status = TripStatus.Planned
                    }, userId);
            }

            // Act - Add city to trip
            await using (var addCityContext = _db.CreateContext())
            {
                var tripRepository = new SqlTripRepository(addCityContext);

                var handler = new TripCityHandler(tripRepository, _currentUser.Object, _cities);

                await handler.AddCityAsync(tripId, CopenhagenId);
            }

            // Assert - Verify city was added
            await using (var verifyContext = _db.CreateContext())
            {
                var repository = new SqlTripRepository(verifyContext);

                var result = await repository.GetDetailsAsync(tripId);

                result!.Cities.Count.Should().Be(1);
            }
        }

        [Fact]
        public async Task AddCityToTripAsync_WhenUserDoesNotOwnTrip_ThrowsExceptionAndDoesNotAddCity()
        {
            // Arrange - Create two users
            int ownerId;
            int otherUserId;

            await using (var userContext = _db.CreateContext())
            {
                var registerHandler = new RegisterHandler(
                    _cities,
                    new SqlUserAccountRepository(userContext),
                    new AspNetPasswordHasher(),
                    TimeProvider.System);

                ownerId = await registerHandler.RegisterAsync(new RegisterRequest
                {
                    FirstName = "Anna",
                    LastName = "Hansen",
                    Birthday = new DateOnly(1990, 1, 1),
                    UserName = "anna123",
                    ExternalCityId = CopenhagenId,
                    Password = "Abc123!"
                });

                otherUserId = await registerHandler.RegisterAsync(new RegisterRequest
                {
                    FirstName = "Peter",
                    LastName = "Jensen",
                    Birthday = new DateOnly(1992, 1, 1),
                    UserName = "peter123",
                    ExternalCityId = CopenhagenId,
                    Password = "Abc123!"
                });
            }

            // Set authenticated user to someone other than the owner
            _currentUser
                .Setup(user => user.UserId)
                .Returns(otherUserId);

            // Create trip belonging to the owner
            int tripId;

            await using (var tripContext = _db.CreateContext())
            {
                var tripRepository = new SqlTripRepository(tripContext);

                tripId = await tripRepository.CreateTripForUserAsync(
                    new CreateTripDTO
                    {
                        StartDate = new DateTime(2027, 7, 1),
                        EndDate = new DateTime(2027, 7, 31),
                        IsCompleted = false,
                        Status = TripStatus.Planned
                    }, ownerId);
            }

            // Act - Attempt to add city to another user's trip
            await using (var addCityContext = _db.CreateContext())
            {
                var tripRepository = new SqlTripRepository(addCityContext);

                var handler = new TripCityHandler(tripRepository, _currentUser.Object, _cities);

                Func<Task> act = () =>
                    handler.AddCityAsync(tripId, CopenhagenId);

                // Assert - Verify ownership validation
                await act.Should().ThrowAsync<TravelAppForbiddenException>();
            }
        }

        #endregion
    }
}