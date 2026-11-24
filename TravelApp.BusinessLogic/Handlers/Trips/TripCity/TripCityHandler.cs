
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Trips.TripCity
{
    /// <summary>Handler for managing trip-city relationships.</summary>
    public class TripCityHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new instance of the <see cref="TripCityHandler"/> class.</summary>
        public TripCityHandler(IUnitOfWork unitOfWork, ICurrentUser currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        /// <summary>Adds a city to a trip.</summary>
        public async Task AddCityAsync(int tripId, int cityId)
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

            bool cityExists = await _unitOfWork.Locations.CityExistsAsync(cityId);
            if (!cityExists)
            {
                throw new TravelAppNotFoundException($"City {cityId} was not found.");
            }

            await _unitOfWork.Trips.AddCityToTripAsync(tripId, cityId);
            await _unitOfWork.CommitAsync();
        }

        /// <summary>Removes a city from a trip.</summary>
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
