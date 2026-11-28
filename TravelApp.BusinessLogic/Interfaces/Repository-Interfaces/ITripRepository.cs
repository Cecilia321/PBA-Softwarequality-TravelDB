using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.DTOs.Pagination;
using TravelApp.BusinessLogic.DTOs.Trips;

namespace TravelApp.BusinessLogic.Interfaces
{
    /// <summary>Defines database operations for trips.</summary>
    public interface ITripRepository
    {
        #region Create
        /// <summary>Adds trip for user.</summary>
        Task<int> CreateTripForUserAsync(CreateTripDTO trip, int userId);

        /// <summary>Calls <see cref="CreateTripForUserAsync"/> and then <see cref="AddCityToTripAsync"/> for each destination, in one transaction.</summary>
        /// <param name="trip">The trip to create.</param>
        /// <param name="userId">The owner of the trip.</param>
        /// <param name="destinations">The destinations passed to <see cref="AddCityToTripAsync"/>. May be empty.</param>
        /// <returns>The created trip identifier.</returns>
        Task<int> CreateTripForUserAndAddCitiesInATranscationAsync(CreateTripDTO trip, int userId, IReadOnlyList<ImportedCityDTO> destinations);
        #endregion

        #region Read all for user
        /// <summary>Retrieves trip summaries for user with optional filtering by country and continent.</summary>
        Task<PagedResultDTO<TripSummaryDTO>> GetSummariesByUserAsync(int userId, int? countryId, int? continentId, int pageNumber, int pageSize);
        #endregion

        #region Read By Id
        /// <summary>Retrieves trip details by id.</summary>
        Task<TripDetailsDTO?> GetDetailsAsync(int tripId);
        #endregion

        #region Update
        /// <summary>Updates trip.</summary>
        Task UpdateAsync(int tripId, UpdateTripDTO update);
        #endregion

        #region Delete
        /// <summary>Deletes trip.</summary>
        Task DeleteAsync(int tripId);
        #endregion

        #region Stops in trip
        /// <summary>Saves a city on a trip, including the city when it is not stored yet.</summary>
        Task AddCityToTripAsync(int tripId, ImportedCityDTO destination);

        /// <summary>Removes City from trip</summary>
        Task RemoveCityFromTripAsync(int tripId, int cityId);
        #endregion

        #region Access and relations
        Task<int?> GetTripOwnerIdAsync(int tripId);

        /// <summary>Loads the owner and destination count for adding a city to a trip.</summary>
        Task<AddTripPrepInfoDTO?> GetAddTripPrepInfoAsync(int tripId);
        #endregion
    }
}
