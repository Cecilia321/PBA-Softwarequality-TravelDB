using TravelApp.BusinessLogic.DTOs.Reviews;

namespace TravelApp.BusinessLogic.Interfaces.Repository_Interfaces
{
    /// <summary>Defines database operations for reviews.</summary>
    public interface IReviewRepository
    {
        #region Create
        /// <summary>Creates a review for a trip and user.</summary>
        Task CreateReviewForUserAsync(CreateReviewDTO review, int tripId, int userId);

        Task<int?> GetTripOwnerIdAsync(int tripId);
        #endregion

        #region Read All
        /// <summary>Retrieves all reviews for a trip, optionally filtered by star rating.</summary>
        Task<List<ReviewSummaryDTO>> GetAllReviewsAsync(int tripId, byte? stars);
        #endregion

        #region Read By Id
        /// <summary>Retrieves a review by its unique identifier.</summary>
        Task<ReviewDetailsDTO?> GetReviewByIdAsync(int reviewId);
        #endregion

        #region Update
        /// <summary>Updates a review's content and star rating.</summary>
        Task UpdateAsync(int reviewId, UpdateReviewDTO update);

        /// <summary>Retrieves the author information for a review.</summary>
        Task<int?> GetReviewAuthorIdAsync(int reviewId);
        #endregion

        #region Delete
        /// <summary>Deletes a review by its identifier.</summary>
        Task DeleteAsync(int reviewId);
        #endregion
    }
}
