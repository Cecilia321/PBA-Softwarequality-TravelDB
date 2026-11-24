using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Reviews.DeleteReviews
{
    /// <summary>Handler for deleting a review.</summary>
    public class DeleteReviewHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new instance of the <see cref="DeleteReviewHandler"/> class.</summary>
        public DeleteReviewHandler(IUnitOfWork unitOfWork, ICurrentUser currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        /// <summary>Deletes an existing review.</summary>
        public async Task DeleteReviewAsync(int reviewId)
        {

            int? authorId = await _unitOfWork.Reviews.GetReviewAuthorIdAsync(reviewId);

            if (authorId is null)
            {
                throw new TravelAppNotFoundException($"Review {reviewId} was not found.");
            }

            if (authorId != _currentUser.UserId && !_currentUser.IsAdmin)
            {
                throw new TravelAppForbiddenException("You cannot delete this review.");
            }

            await _unitOfWork.Reviews.DeleteAsync(reviewId);
            await _unitOfWork.CommitAsync();
        }
    }
}
