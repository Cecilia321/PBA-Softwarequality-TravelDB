
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Trips.TripCity
{
    /// <summary>Handler for managing trip-city relationships.</summary>
    public class TripCityHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUser _currentUser;
        private readonly ExternalCityResolver _externalCityResolver;

        public TripCityHandler(IUnitOfWork unitOfWork, ICurrentUser currentUser, ExternalCityResolver externalCityResolver)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _externalCityResolver = externalCityResolver;
        }

        /// <summary>Adds a selected external city to a trip.</summary>
        public async Task AddCityAsync(int tripId, int externalCityId)
        {
            int? ownerId = await _unitOfWork.Trips.GetTripOwnerIdAsync(tripId);
            if (ownerId is null)
            {
                throw new TravelAppNotFoundException($"Trip {tripId} was not found.");
            }

            if (ownerId != _currentUser.UserId)
            {
                throw new TravelAppForbiddenException("You cannot modify another user's trip.");
            }

            ImportedCityDTO destination = await _externalCityResolver.ResolveAsync(externalCityId);

            await _unitOfWork.Trips.AddExternalCityToTripAsync(tripId, destination);
            await _unitOfWork.CommitAsync();
        }

        /// <summary>Removes a local city from a trip.</summary>
        public async Task RemoveCityAsync(int tripId, int cityId)
        {
            int? ownerId = await _unitOfWork.Trips.GetTripOwnerIdAsync(tripId);
            if (ownerId is null)
            {
                throw new TravelAppNotFoundException($"Trip {tripId} was not found.");
            }
            if (ownerId != _currentUser.UserId)
            {
                throw new TravelAppForbiddenException("You cannot modify another user's trip.");
            }

            await _unitOfWork.Trips.RemoveCityFromTripAsync(tripId, cityId);
            await _unitOfWork.CommitAsync();
        }
    }
}
