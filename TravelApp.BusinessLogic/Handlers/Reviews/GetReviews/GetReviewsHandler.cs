using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Review;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Trips;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.Repository_Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Reviews.GetReviews
{
    /// <summary>Handler for retrieving all reviews for a trip.</summary>
    public class GetReviewsHandler
    {
        private readonly ITripRepository _trips;
        private readonly IReviewRepository _reviews;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new instance of the <see cref="GetReviewsHandler"/> class.</summary>
        /// <param name="trips">The trips repository.</param>
        /// <param name="reviews">The reviews repository.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        public GetReviewsHandler(ITripRepository trips, IReviewRepository reviews, ICurrentUser currentUser)
        {
            _trips = trips;
            _reviews = reviews;
            _currentUser = currentUser;
        }

        /// <summary>Retrieves reviews for a trip with optional filtering and sorting.</summary>
        public async Task<List<GetReviewsResponse>> GetAllReviewsAsync(int tripId, byte? stars)
        {
            if (stars.HasValue && (stars.Value < 1 || stars.Value > 5))
            {
                throw new TravelAppValidationException("Stars must be between 1 and 5.");
            }

            int? ownerId = await _trips.GetTripOwnerIdAsync(tripId);
            if (ownerId is null)
            {
                throw new TravelAppNotFoundException($"Trip {tripId} was not found.");
            }
            if (ownerId != _currentUser.UserId)
            {
                throw new TravelAppForbiddenException("You cannot view reviews for another user's trip.");
            }

            List<ReviewSummaryDTO> reviews = await _reviews.GetAllReviewsAsync(tripId, stars);
            return reviews.Select(review => new GetReviewsResponse
            {
                Id = review.Id,
                Content = review.Content,
                Stars = review.Stars,
                UserId = review.UserId,
                FirstName = review.FirstName,
                LastName = review.LastName
            }).ToList();
        }
    }
}
