using Microsoft.EntityFrameworkCore;
using TravelApp.BusinessLogic.DTOs.Review;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces.Repository_Interfaces;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;

namespace TravelApp.DataAccess.SQLRepositories
{
    /// <summary>SQL Server implementation of the review repository.</summary>
    public class SqlReviewRepository : IReviewRepository
    {
        private readonly TravelDbContext _context;

        /// <summary>Initializes a new instance of the <see cref="SqlReviewRepository"/> class.</summary>
        public SqlReviewRepository(TravelDbContext context)
        {
            _context = context;
        }

        #region Create
        /// <summary>Creates a review for a trip and user.</summary>
        public async Task CreateReviewForUserAsync(CreateReviewDTO review, int tripId, int userId)
        {
            Review entity = new Review
            {
                Content = review.Content,
                Stars = review.Stars,
                TripId = tripId,
                UserId = userId
            };

            await _context.Reviews.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<int?> GetTripOwnerIdAsync(int tripId)
        {
            return await _context.Trips
                .AsNoTracking()
                .Where(trip => trip.Id == tripId)
                .Select(trip => (int?)trip.UserId)
                .FirstOrDefaultAsync();
        }

        #endregion

        #region Read All
        /// <summary>Retrieves all reviews for a trip, optionally filtered by star rating.</summary>
        public async Task<List<ReviewSummaryDTO>> GetAllReviewsAsync(int tripId, byte? stars)
        {
            IQueryable<Review> reviews = _context.Reviews.AsNoTracking()
                .Where(review => review.Trip!.Id == tripId && review.Trip.IsCompleted);
            if (stars.HasValue)
            {
                reviews = reviews.Where(review => review.Stars == stars.Value);
            }

            List<ReviewSummaryDTO> result = await reviews
                .OrderByDescending(review => review.Stars)
                .Select(review => new ReviewSummaryDTO
                {
                    Id = review.Id,
                    Content = review.Content,
                    Stars = review.Stars,
                    UserId = review.UserId,
                    FirstName = review.User.FirstName,
                    LastName = review.User.LastName
                })
                .ToListAsync();

            return result;
        }
        #endregion

        #region Read By Id
        /// <summary>Retrieves a review by its unique identifier.</summary>
        public async Task<ReviewDetailsDTO?> GetReviewByIdAsync(int reviewId)
        {
            ReviewDetailsDTO? review = await _context.Reviews
                .AsNoTracking().Where(review => review.Id == reviewId && review.Trip!.IsCompleted)
                .Select(review => new ReviewDetailsDTO
                {
                    Id = review.Id,
                    Content = review.Content,
                    Stars = review.Stars,
                    TripId = review.TripId,
                    UserId = review.UserId,
                    FirstName = review.User.FirstName,
                    LastName = review.User.LastName
                })
                .FirstOrDefaultAsync();

            return review;
        }
        #endregion

        #region Update
        /// <summary>Updates the content and rating of a review.</summary>
        public async Task UpdateAsync(int reviewId, UpdateReviewDTO update)
        {
            Review? review = await _context.Reviews.FirstOrDefaultAsync(review => review.Id == reviewId);

            if (review is null)
            {
                throw new TravelAppNotFoundException($"Review {reviewId} was not found.");
            }
            if (update.Content is not null)
            {
                review.Content = update.Content;
            }
            if (update.Stars is not null)
            {
                review.Stars = update.Stars.Value;
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>Retrieves the author ID of a review.</summary>
        public async Task<int?> GetReviewAuthorIdAsync(int reviewId)
        {
            return await _context.Reviews
                .AsNoTracking().Where(review => review.Id == reviewId).Select(review => (int?)review.User!.Id)
                .FirstOrDefaultAsync();
        }
        #endregion

        #region Delete
        /// <summary>Deletes a review by its identifier.</summary>
        public async Task DeleteAsync(int reviewId)
        {
            Review? review = await _context.Reviews.FirstOrDefaultAsync(review => review.Id == reviewId);

            if (review is null)
            {
                throw new TravelAppNotFoundException($"Review {reviewId} was not found.");
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
        }
        #endregion
    }
}
