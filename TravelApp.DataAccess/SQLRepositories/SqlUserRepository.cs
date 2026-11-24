using Microsoft.EntityFrameworkCore;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.DTOs.Users;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;

namespace TravelApp.DataAccess.SQLRepositories
{
    /// <summary>Implements database operations for Users using Entity Framework Core.</summary>
    public class SqlUserRepository : IUserRepository
    {
        private readonly TravelDbContext _context;

        private readonly LocationImportService _locationImportService;

        /// <summary>Initializes a new instance of the <see cref="SqlUserRepository"/> class.</summary>
        /// <param name="context">The Entity Framework Core context connected to SQL Server.</param>
        public SqlUserRepository(TravelDbContext context, LocationImportService locationImportService)
        {
            _context = context;
            _locationImportService = locationImportService;
        }

        #region Get Visited Countries 
        /// <inheritdoc />
        public async Task<List<VisitedCountryDTO>> GetVisitedCountriesAsync(int userId)
        {
            return await _context.Trips
                .AsNoTracking()
                .Where(trip => trip.UserId == userId && trip.IsCompleted)
                .SelectMany(trip => trip.Cities)
                .Select(city => new VisitedCountryDTO
                {
                    Id = city.Country.Id,
                    ContinentId = city.Country.ContinentId,
                    Name = city.Country.Name
                })
                .Distinct()
                .OrderBy(country => country.Name)
                .ToListAsync();
        }
        #endregion

        #region Read - By ID

        /// <inheritdoc />
        public async Task<bool> UserExistsAsync(int userId)
        {
            bool userExists = await _context.Users.AsNoTracking().AnyAsync(user => user.Id == userId);

            return userExists;
        }

        /// <inheritdoc />
        public async Task<UserProfileDTO?> GetProfileAsync(int userId)
        {
            return await _context.VwUserProfiles.AsNoTracking()
                .Where(profile => profile.UserId == userId)
                .Select(profile => new UserProfileDTO
                {
                    UserId = profile.UserId,
                    FullName = profile.FullName,
                    Age = profile.Age,
                    HomeCity = profile.HomeCity,
                    HomeCountry = profile.HomeCountry,
                    MemberSince = profile.MemberSince,
                    ReviewedTrips = profile.ReviewedTrips,
                    ReviewCount = profile.ReviewCount
                })
                .FirstOrDefaultAsync();
        }
        #endregion

        #region Update - Users

        /// <inheritdoc />
        public async Task<bool> UpdateUserAsync(UserBasicInfoDto userToUpdate)
        {
            User? userInDb = await _context.Users.FirstOrDefaultAsync(user => user.Id == userToUpdate.Id);

            if (userInDb is null)
            {
                return false;
            }

            if (string.IsNullOrEmpty(userToUpdate.FirstName) is false)
            {
                userInDb.FirstName = userToUpdate.FirstName;
            }

            if (string.IsNullOrEmpty(userToUpdate.LastName) is false)
            {
                userInDb.LastName = userToUpdate.LastName;
            }

            _context.Entry(userInDb).Property("CityId").CurrentValue = userToUpdate.CityId;

            return true;
        }

        #endregion

        #region Delete - Users
        /// <inheritdoc />
        public async Task DeleteAsync(int userId)
        {
            User? user = await _context.Users.FirstOrDefaultAsync(user => user.Id == userId);

            if (user is null)
            {
                throw new TravelAppNotFoundException($"User with ID {userId} was not found.");
            }

            _context.Users.Remove(user);
        }
        #endregion

        /// <summary>Sets a user's home city using an external location.</summary>
        public async Task SetHomeCityAsync(int userId, ImportedCityDTO destination)
        {
            User user = await _context.Users.FirstOrDefaultAsync(user => user.Id == userId)
                ?? throw new TravelAppNotFoundException($"User {userId} was not found.");

            City city = await _locationImportService.FindOrCreateCityAsync(destination);
            user.City = city;
        }
    }
}
