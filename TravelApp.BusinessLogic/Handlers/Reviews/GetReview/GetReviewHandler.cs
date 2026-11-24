using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Review;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Trips;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.UnitOfWork_Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Reviews.GetReview
{
    /// <summary>Handler for retrieving a review by its identifier.</summary>
    public class GetReviewHandler
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new instance of the <see cref="GetReviewHandler"/> class.</summary>
        /// <param name="unitOfWorkFactory">The unit of work factory.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        public GetReviewHandler(IUnitOfWorkFactory unitOfWorkFactory, ICurrentUser currentUser)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _currentUser = currentUser;
        }

        /// <summary>Retrieves a review by its identifier.</summary>
        public async Task<GetReviewResponse> GetReviewById(int reviewId)
        {
            await using IUnitOfWork unitOfWork = _unitOfWorkFactory.Create();

            ReviewDetailsDTO? review = await unitOfWork.Reviews.GetReviewByIdAsync(reviewId);
            if (review is null)
            {
                throw new TravelAppNotFoundException($"Review {reviewId} was not found.");
            }

            int? ownerId = await unitOfWork.Trips.GetTripOwnerIdAsync(review.TripId);
            if (ownerId != _currentUser.UserId)
            {
                throw new TravelAppForbiddenException("You cannot view reviews for another user's trip.");
            }

            return new GetReviewResponse
            {
                Id = review.Id,
                Content = review.Content,
                Stars = review.Stars,
                TripId = review.TripId,
                UserId = review.UserId,
                FirstName = review.FirstName,
                LastName = review.LastName
            };
        }
    }
}
