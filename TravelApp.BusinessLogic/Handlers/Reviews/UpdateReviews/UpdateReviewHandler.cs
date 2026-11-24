using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Review;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.UnitOfWork_Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Reviews.UpdateReviews
{
    /// <summary>Handler for updating a review.</summary>
    public class UpdateReviewHandler
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new instance of the UpdateReviewHandler class.</summary>
        /// <param name="unitOfWorkFactory">The unit of work factory.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        public UpdateReviewHandler(IUnitOfWorkFactory unitOfWorkFactory, ICurrentUser currentUser)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _currentUser = currentUser;
        }

        /// <summary>Updates an existing review.</summary>
        public async Task UpdateReviewAsync(int reviewId, UpdateReviewRequest request)
        {
            await using IUnitOfWork unitOfWork = _unitOfWorkFactory.Create();

            int? authorId = await unitOfWork.Reviews.GetReviewAuthorIdAsync(reviewId);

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

            await unitOfWork.Reviews.UpdateAsync(reviewId, update);
            await unitOfWork.CommitAsync();
        }
    }
}