
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Review;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.Repository_Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Reviews.CreateReview
{
    /// <summary>Handler for creating a review.</summary>
    public class CreateReviewHandler
    {
        private readonly ITripRepository _trips;
        private readonly IReviewRepository _reviews;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new instance of the <see cref="CreateReviewHandler"/> class.</summary>
        /// <param name="trips">The trips repository.</param>
        /// <param name="reviews">The reviews repository.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        public CreateReviewHandler(ITripRepository trips, IReviewRepository reviews, ICurrentUser currentUser)
        {
            _trips = trips;
            _reviews = reviews;
            _currentUser = currentUser;
        }

        /// <summary>Creates a review for a trip.</summary>
        public async Task CreateReviewAsync(int tripId, CreateReviewRequest request)
        {
            int? ownerId = await _trips.GetTripOwnerIdAsync(tripId);
            if (ownerId is null)
            {
                throw new TravelAppNotFoundException($"Trip {tripId} was not found.");
            }

            if (ownerId != _currentUser.UserId)
            {
                throw new TravelAppForbiddenException("You must own the trip to write a review.");
            }

            CreateReviewDTO review = new CreateReviewDTO
            {
                Content = request.Content.Trim(),
                Stars = request.Stars
            };

            await _reviews.CreateReviewForUserAsync(review, tripId, _currentUser.UserId);
        }
    }
}
