using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces.Repository_Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Reviews.DeleteReviews
{
    /// <summary>Handler for deleting a review.</summary>
    public class DeleteReviewHandler
    {
        private readonly IReviewRepository _reviews;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new instance of the <see cref="DeleteReviewHandler"/> class.</summary>
        /// <param name="reviews">The reviews repository.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        public DeleteReviewHandler(IReviewRepository reviews, ICurrentUser currentUser)
        {
            _reviews = reviews;
            _currentUser = currentUser;
        }

        /// <summary>Deletes an existing review.</summary>
        public async Task DeleteReviewAsync(int reviewId)
        {
            int? authorId = await _reviews.GetReviewAuthorIdAsync(reviewId);

            if (authorId is null)
            {
                throw new TravelAppNotFoundException($"Review {reviewId} was not found.");
            }

            if (authorId != _currentUser.UserId && !_currentUser.IsAdmin)
            {
                throw new TravelAppForbiddenException("You cannot delete this review.");
            }

            await _reviews.DeleteAsync(reviewId);
        }
    }
}
