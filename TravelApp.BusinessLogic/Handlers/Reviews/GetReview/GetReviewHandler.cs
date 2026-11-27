using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Review;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Trips;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.Repository_Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Reviews.GetReview
{
    /// <summary>Handler for retrieving a review by its identifier.</summary>
    public class GetReviewHandler
    {
        private readonly IReviewRepository _reviews;
        private readonly ITripRepository _trips;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new instance of the <see cref="GetReviewHandler"/> class.</summary>
        /// <param name="reviews">The reviews repository.</param>
        /// <param name="trips">The trips repository.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        public GetReviewHandler(IReviewRepository reviews, ITripRepository trips, ICurrentUser currentUser)
        {
            _reviews = reviews;
            _trips = trips;
            _currentUser = currentUser;
        }

        /// <summary>Retrieves a review by its identifier.</summary>
        public async Task<GetReviewResponse> GetReviewById(int reviewId)
        {
            ReviewDetailsDTO? review = await _reviews.GetReviewByIdAsync(reviewId);
            if (review is null)
            {
                throw new TravelAppNotFoundException($"Review {reviewId} was not found.");
            }

            int? ownerId = await _trips.GetTripOwnerIdAsync(review.TripId);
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
