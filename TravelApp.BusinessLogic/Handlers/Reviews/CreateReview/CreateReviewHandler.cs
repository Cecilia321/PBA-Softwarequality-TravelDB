
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Reviews;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Reviews.CreateReview
{
    /// <summary>Handler for creating a review.</summary>
    public class CreateReviewHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new instance of the <see cref="CreateReviewHandler"/> class.</summary>
        public CreateReviewHandler(IUnitOfWork unitOfWork, ICurrentUser currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        /// <summary>Creates a review for a trip.</summary>
        public async Task CreateReviewAsync(int tripId, CreateReviewRequest request)
        {
            int? ownerId = await _unitOfWork.Trips.GetTripOwnerIdAsync(tripId);
            if (ownerId is null)
            {
                throw new TravelAppNotFoundException(
                    $"Trip {tripId} was not found.");
            }

            if (ownerId != _currentUser.UserId)
            {
                throw new TravelAppForbiddenException(
                    "You must own the trip to write a review.");
            }

            CreateReviewDTO review = new CreateReviewDTO
            {
                Content = request.Content.Trim(),
                Stars = request.Stars
            };

            await _unitOfWork.Reviews.CreateReviewForUserAsync(review, tripId, _currentUser.UserId);
            await _unitOfWork.CommitAsync();
        }
    }
}
