
using Moq;
using FluentAssertions;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Handlers.Users.GetUserProfile;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.IntegrationTests.UserTests
{
    [Collection("Database")]
    public class UserVisitedCountriesTests : IAsyncLifetime
    {
        private const int CopenhagenId = 2618425;
        private const int BerlinId = 2950159;

        private readonly DatabaseFixture _db;
        private readonly GetExternalCityAndCountryHandler _cities;

        private int _currentUserId;
        private readonly Mock<ICurrentUser> _currentUser = new();

        public UserVisitedCountriesTests(DatabaseFixture db)
        {
            _db = db;

            // The current user identity is mocked
            Mock<ICurrentUser> currentUser = new Mock<ICurrentUser>();
            _currentUser
                .Setup(user => user.UserId)
                .Returns(() => _currentUserId);

            // External locations API is mocked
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

        [Fact]
        public async Task GetVisitedCountriesAsync_WhenUserHasCompletedTrips_ReturnsTheCountries()
        {
            // Arrange - Create user
            await using (var userContext = _db.CreateContext())
            {
                SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(userContext);
                AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
                RegisterHandler registerHandler = new RegisterHandler(_cities, userAccountRepository, passwordHasher, TimeProvider.System);

                _currentUserId = await registerHandler.RegisterAsync(new RegisterRequest
                {
                    FirstName = "Anna",
                    LastName = "Hansen",
                    Birthday = new DateOnly(1990, 1, 1),
                    UserName = "anna123",
                    ExternalCityId = CopenhagenId,
                    Password = "Abc123!"
                });
            }

            // Create trip with two countries
            await using (var tripContext = _db.CreateContext())
            {
                var tripRepository = new SqlTripRepository(tripContext);

                int tripId = await tripRepository.CreateTripForUserAsync(
                    new CreateTripDTO
                    {
                        IsCompleted = true,
                        Status = TripStatus.Completed
                    }, _currentUserId);

                await tripRepository.AddCityToTripAsync(tripId, new ImportedCityDTO
                {
                    ExternalCityId = CopenhagenId,
                    CityName = "Copenhagen",
                    CountryCode = "DK",
                    CountryName = "Denmark",
                    ContinentName = "Europe"
                });

                await tripRepository.AddCityToTripAsync(tripId, new ImportedCityDTO
                {
                    ExternalCityId = BerlinId,
                    CityName = "Berlin",
                    CountryCode = "DE",
                    CountryName = "Germany",
                    ContinentName = "Europe"
                });
            }

            // Act
            await using (var verifyContext = _db.CreateContext())
            {
                var userRepository = new SqlUserRepository(verifyContext);
                var getUserProfile = new GetUserProfileHandler(userRepository, _currentUser.Object);
                UserProfileResponse userProfileResponse = await getUserProfile.GetUserProfileAsync(_currentUserId);
                
                // Assert
                userProfileResponse.VisitedCountryCount.Should().Be(2);
            }
        }

        [InlineData(TripStatus.Planned)]
        [InlineData(TripStatus.Started)]
        [Theory]
        public async Task GetVisitedCountriesAsync_WhenUserHasNotCompletedTrips_Returns0(TripStatus tripStatus)
        {
            // Arrange - Create user
            await using (var userContext = _db.CreateContext())
            {
                SqlUserAccountRepository userAccountRepository = new SqlUserAccountRepository(userContext);
                AspNetPasswordHasher passwordHasher = new AspNetPasswordHasher();
                RegisterHandler registerHandler = new RegisterHandler(_cities, userAccountRepository, passwordHasher, TimeProvider.System);

                _currentUserId = await registerHandler.RegisterAsync(new RegisterRequest
                {
                    FirstName = "Anna",
                    LastName = "Hansen",
                    Birthday = new DateOnly(1990, 1, 1),
                    UserName = "anna123",
                    ExternalCityId = CopenhagenId,
                    Password = "Abc123!"
                });
            }

            // Create trip with one country
            await using (var tripContext = _db.CreateContext())
            {
                var tripRepository = new SqlTripRepository(tripContext);

                int tripId = await tripRepository.CreateTripForUserAsync(
                    new CreateTripDTO
                    {
                        IsCompleted = false,
                        Status = tripStatus
                    }, _currentUserId);

                await tripRepository.AddCityToTripAsync(tripId, new ImportedCityDTO
                {
                    ExternalCityId = CopenhagenId,
                    CityName = "Copenhagen",
                    CountryCode = "DK",
                    CountryName = "Denmark",
                    ContinentName = "Europe"
                });
            }

            // Act
            await using (var verifyContext = _db.CreateContext())
            {
                var userRepository = new SqlUserRepository(verifyContext);
                var getUserProfile = new GetUserProfileHandler(userRepository, _currentUser.Object);
                UserProfileResponse userProfileResponse = await getUserProfile.GetUserProfileAsync(_currentUserId);

                // Assert
                userProfileResponse.VisitedCountryCount.Should().Be(0);
            }
        }

    }
}
