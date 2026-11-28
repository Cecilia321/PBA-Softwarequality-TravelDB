using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.DTOs.Users;

namespace TravelApp.BusinessLogic.Interfaces
{
    /// <summary>Defines database operations for users.</summary>
    public interface IUserRepository
    {

        #region Read - All Profiles & VisitedCountries

        /// <summary>Retrieves countries visited by a user on completed trips.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>The visited countries.</returns>
        Task<List<VisitedCountryDTO>> GetVisitedCountriesAsync(int userId);

        /// <summary>Retrieves unique cities visited by a user on completed trips.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>The visited cities.</returns>
        Task<List<VisitedCityDTO>> GetVisitedCitiesAsync(int userId);

        /// <summary>Retrieves destination visits from a user's completed trips.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>One row per visit, newest end date first.</returns>
        Task<List<TravelHistoryDTO>> GetTravelHistoryAsync(int userId);

        #endregion

        #region Read - By ID

        /// <summary>Checks whether a user exists.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>true when the user exists; otherwise, false.</returns>
        Task<bool> UserExistsAsync(int userId);


        /// <summary>Retrieves one detailed user profile by ID.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>The detailed profile, or null when the user does not exist.</returns>
        Task<UserProfileDTO?> GetProfileAsync(int userId);

        #endregion

        #region Update - Users

        /// <summary>Updates a user's basic info: first name, last name, home city, and privacy.</summary>
        /// <param name="userToUpdate">The basic user fields to persist.</param>
        /// <returns>true when the user exists and the update is saved; otherwise, false.</returns>
        Task<bool> UpdateUserAsync(UserBasicInfoDto userToUpdate);

        #endregion

        #region Delete - Users
        /// <summary>Deletes a user.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>A task that completes when the user is deleted.</returns>
        Task DeleteAsync(int userId);

        #endregion

        /// <summary>Saves a user's home city, including the city when it is not stored yet.</summary>
        Task SetHomeCityAsync(int userId, ImportedCityDTO destination);
    }
}
