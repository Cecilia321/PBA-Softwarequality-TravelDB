using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;
namespace TravelApp.BusinessLogic.Handlers.Trips.CreateTrip
{
    /// <summary>Creates a trip for the current user.</summary>
    public class CreateTripHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new instance of the <see cref="CreateTripHandler"/> class.</summary>
        /// <param name="unitOfWork">The unit of work factory.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        public CreateTripHandler(IUnitOfWork unitOfWork, ICurrentUser currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        /// <summary>Creates a trip from the request.</summary>
        /// <param name="request">The trip details to create.</param>
        /// <returns>The created trip.</returns>
        /// <exception cref="TravelAppValidationException">Thrown when the start date is after the end date or the plan notes are empty.</exception>
        /// <exception cref="TravelAppNotFoundException">Thrown when the current user does not exist.</exception>
        public async Task CreateTripAsync(CreateTripRequest request)
        {
            if (request.StartDate > request.EndDate)
            {
                throw new TravelAppValidationException("Start date cannot be after end date.");
            }

            if (request.PlanNotes is not null && string.IsNullOrWhiteSpace(request.PlanNotes))
            {
                throw new TravelAppValidationException("Trip plan notes cannot be empty.");
            }

            bool userExists = await _unitOfWork.Users.UserExistsAsync(_currentUser.UserId);
            if (!userExists)
            {
                throw new TravelAppNotFoundException("The current user was not found.");
            }

            CreateTripDTO trip = new CreateTripDTO
            {
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                PlanNotes = request.PlanNotes?.Trim(),
                IsCompleted = false
            };

            await _unitOfWork.Trips.CreateTripForUserAsync(trip, _currentUser.UserId);
            await _unitOfWork.CommitAsync();
        }
    }
}