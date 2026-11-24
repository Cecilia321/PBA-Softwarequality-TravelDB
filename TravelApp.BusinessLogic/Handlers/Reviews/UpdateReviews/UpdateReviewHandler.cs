
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Reviews;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Reviews.UpdateReview
{
    /// <summary>Handler for updating a review.</summary>
    public class UpdateReviewHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new instance of the UpdateReviewHandler class.</summary>
        public UpdateReviewHandler(IUnitOfWork unitOfWork, ICurrentUser currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        /// <summary>Updates an existing review.</summary>
        public async Task UpdateReviewAsync(int reviewId, UpdateReviewRequest request)
        {
            int? authorId = await _unitOfWork.Reviews.GetReviewAuthorIdAsync(reviewId);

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

            await _unitOfWork.Reviews.UpdateAsync(reviewId, update);
            await _unitOfWork.CommitAsync();
        }
    }
}