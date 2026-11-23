
using TravelApp.BusinessLogic.Auth;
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
        public async Task<CreateReviewResponse> CreateReviewAsync(int tripId, CreateReviewRequest request)
        {
            TripAccessInfoDTO? access = await _unitOfWork.Trips.GetAccessInfoAsync(tripId, _currentUser.UserId);
            if (access is null)
            {
                throw new TravelAppNotFoundException($"Trip {tripId} was not found.");
            }

            if (!access.IsParticipant)
            {
                throw new TravelAppForbiddenException("You must be a trip participant to write a review.");
            }

            Review review = new Review
            {
                Content = request.Content.Trim(),
                Stars = request.Stars
            };

            await unitOfWork.Reviews.CreateReviewForUserAsync(review, tripId, _currentUser.UserId);

            await unitOfWork.CommitAsync();

            return new CreateReviewResponse
            {
                Id = review.Id,
                Content = review.Content,
                Stars = review.Stars,
                TripId = tripId,
                UserId = _currentUser.UserId
            };
        }
    }
}
