using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Review;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces.Repository_Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Reviews.UpdateReviews
{
    /// <summary>Handler for updating a review.</summary>
    public class UpdateReviewHandler
    {
        private readonly IReviewRepository _reviews;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new instance of the UpdateReviewHandler class.</summary>
        /// <param name="reviews">The reviews repository.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        public UpdateReviewHandler(IReviewRepository reviews, ICurrentUser currentUser)
        {
            _reviews = reviews;
            _currentUser = currentUser;
        }

        /// <summary>Updates an existing review.</summary>
        public async Task UpdateReviewAsync(int reviewId, UpdateReviewRequest request)
        {
            int? authorId = await _reviews.GetReviewAuthorIdAsync(reviewId);

            if (authorId is null)
            {
                throw new TravelAppNotFoundException($"Review {reviewId} was not found.");
            }

            if (authorId != _currentUser.UserId)
            {
                throw new TravelAppForbiddenException("You cannot update this review.");
            }

            if (request.Content is null && request.Stars is null)
            {
                throw new TravelAppValidationException("At least one field must be provided.");
            }

            if (request.Content is not null && string.IsNullOrWhiteSpace(request.Content))
            {
                throw new TravelAppValidationException("Review content cannot be empty.");
            }

            UpdateReviewDTO update = new UpdateReviewDTO
            {
                Content = request.Content?.Trim(),
                Stars = request.Stars
            };

            await _reviews.UpdateAsync(reviewId, update);
        }
    }
}
