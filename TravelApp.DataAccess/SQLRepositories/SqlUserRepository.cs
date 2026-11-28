using Microsoft.Data.SqlClient;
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


        /// <summary>Initializes a new instance of the <see cref="SqlUserRepository"/> class.</summary>
        /// <param name="context">The Entity Framework Core context connected to SQL Server.</param>
        public SqlUserRepository(TravelDbContext context)
        {
            _context = context;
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

        /// <inheritdoc />
        public async Task<List<VisitedCityDTO>> GetVisitedCitiesAsync(int userId)
        {
            return await _context.Trips
                .AsNoTracking()
                .Where(trip => trip.UserId == userId && trip.IsCompleted)
                .SelectMany(trip => trip.Cities)
                .Select(city => new VisitedCityDTO
                {
                    Id = city.Id,
                    Name = city.Name,
                    Country = city.Country.Name
                })
                .Distinct()
                .OrderBy(city => city.Name)
                .ThenBy(city => city.Country)
                .ToListAsync();
        }

        /// <inheritdoc />
        public async Task<List<TravelHistoryDTO>> GetTravelHistoryAsync(int userId)
        {
            return await _context.Trips
                .AsNoTracking()
                .Where(trip => trip.UserId == userId && trip.IsCompleted)
                .SelectMany(trip => trip.Cities, (trip, city) => new TravelHistoryDTO
                {
                    City = city.Name,
                    Country = city.Country.Name,
                    TripId = trip.Id,
                    StartDate = trip.StartDate,
                    EndDate = trip.EndDate,
                    DurationDays = _context.VwTripOverviews
                        .Where(overview => overview.TripId == trip.Id)
                        .Select(overview => overview.DurationDays ?? 0)
                        .FirstOrDefault()
                })
                .OrderByDescending(visit => visit.EndDate)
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
                    CompletedTrips = profile.CompletedTrips,
                    PlannedTrips = profile.PlannedTrips,
                    VisitedCountryCount = profile.VisitedCountryCount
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

            await _context.SaveChangesAsync();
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
                throw new TravelAppNotFoundException($"Bruger med id {userId} blev ikke fundet.");
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
        #endregion

        /// <summary>Saves a user's home city, including the city when it is not stored yet.</summary>
        public async Task SetHomeCityAsync(int userId, ImportedCityDTO destination)
        {
            User user = await _context.Users.FirstOrDefaultAsync(user => user.Id == userId) ?? throw new TravelAppNotFoundException($"Bruger {userId} blev ikke fundet.");

            City city = await SqlQueryBuilder.FindOrCreateCityAsync(_context, destination);
            user.City = city;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException exception) when (IsMissingCity(exception))
            {
                throw new TravelAppValidationException("Byen findes ikke.", exception);
            }
        }

        /// <summary>Checks whether a database exception represents a missing home city.</summary>
        private static bool IsMissingCity(DbUpdateException exception)
        {
            if (exception.InnerException is not SqlException sqlException)
            {
                return false;
            }

            bool isConstraintViolation = sqlException.Number == 547;
            bool isUserCityIdForeignKeyMissingInCityTable = sqlException.Message.Contains("FK_User_City_CityId", StringComparison.Ordinal);

            return isConstraintViolation && isUserCityIdForeignKeyMissingInCityTable;
        }
    }
}
