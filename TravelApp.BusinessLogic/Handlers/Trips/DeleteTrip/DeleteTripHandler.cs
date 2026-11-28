using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Trips.DeleteTrip
{
    /// <summary>Deletes a trip the current user is allowed to remove.</summary>
    public class DeleteTripHandler
    {
        private readonly ITripRepository _trips;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new instance of the <see cref="DeleteTripHandler"/> class.</summary>
        /// <param name="trips">The trips repository.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        public DeleteTripHandler(ITripRepository trips, ICurrentUser currentUser)
        {
            _trips = trips;
            _currentUser = currentUser;
        }

        /// <summary>Deletes the trip with the specified identifier.</summary>
        /// <param name="tripId">The trip identifier.</param>
        /// <exception cref="TravelAppNotFoundException">Thrown when the trip does not exist.</exception>
        /// <exception cref="TravelAppForbiddenException">Thrown when the current user cannot delete the trip.</exception>
        public async Task DeleteTripAsync(int tripId)
        {
            int? ownerId = await _trips.GetTripOwnerIdAsync(tripId);
            if (ownerId is null)
            {
                throw new TravelAppNotFoundException($"Rejse {tripId} blev ikke fundet.");
            }

            AccessRules.RequireCurrentUserIsOwnerOrAdmin(_currentUser, ownerId.Value, "Du kan ikke slette en anden brugers rejse.");

            await _trips.DeleteAsync(tripId);
        }
    }
}
