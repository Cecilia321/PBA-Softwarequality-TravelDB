using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Trips.DeleteTrip
{
    /// <summary>Deletes a trip the current user is allowed to remove.</summary>
    public class DeleteTripHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new instance of the <see cref="DeleteTripHandler"/> class.</summary>
        /// <param name="unitOfWork">The unit of work factory.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        public DeleteTripHandler(IUnitOfWork unitOfWork, ICurrentUser currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        /// <summary>Deletes the trip with the specified identifier.</summary>
        /// <param name="tripId">The trip identifier.</param>
        /// <exception cref="TravelAppNotFoundException">Thrown when the trip does not exist.</exception>
        /// <exception cref="TravelAppForbiddenException">Thrown when the current user cannot delete the trip.</exception>
        public async Task DeleteTripAsync(int tripId)
        {

            int? ownerId = await _unitOfWork.Trips.GetTripOwnerIdAsync(tripId);
            if (ownerId is null)
            {
                throw new TravelAppNotFoundException($"Trip {tripId} was not found.");
            }

            if (ownerId != _currentUser.UserId)
            {
                throw new TravelAppForbiddenException("You cannot delete another user's trip.");
            }

            await _unitOfWork.Trips.DeleteAsync(tripId);
            await _unitOfWork.CommitAsync();
        }
    }
}