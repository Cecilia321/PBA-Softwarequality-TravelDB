using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.UnitOfWork_Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Reviews.DeleteReviews
{
    /// <summary>Handler for deleting a review.</summary>
    public class DeleteReviewHandler
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new instance of the <see cref="DeleteReviewHandler"/> class.</summary>
        /// <param name="unitOfWorkFactory">The unit of work factory.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        public DeleteReviewHandler(IUnitOfWorkFactory unitOfWorkFactory, ICurrentUser currentUser)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _currentUser = currentUser;
        }

        /// <summary>Deletes an existing review.</summary>
        public async Task DeleteReviewAsync(int reviewId)
        {
            await using IUnitOfWork unitOfWork = _unitOfWorkFactory.Create();

            int? authorId = await unitOfWork.Reviews.GetReviewAuthorIdAsync(reviewId);

            if (authorId is null)
            {
                throw new TravelAppNotFoundException($"Review {reviewId} was not found.");
            }

            if (authorId != _currentUser.UserId && !_currentUser.IsAdmin)
            {
                throw new TravelAppForbiddenException("You cannot delete this review.");
            }

            await unitOfWork.Reviews.DeleteAsync(reviewId);
            await unitOfWork.CommitAsync();
        }
    }
}
