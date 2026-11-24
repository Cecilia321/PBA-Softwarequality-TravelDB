
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.UnitOfWork_Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Trips.TripCity
{
    /// <summary>Handler for managing trip-city relationships.</summary>
    public class TripCityHandler
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new instance of the <see cref="TripCityHandler"/> class.</summary>
        /// <param name="unitOfWorkFactory">The unit of work factory.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        public TripCityHandler(IUnitOfWorkFactory unitOfWorkFactory, ICurrentUser currentUser)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _currentUser = currentUser;
        }

        /// <summary>Adds a city to a trip.</summary>
        public async Task AddCityAsync(int tripId, int cityId)
        {
            await using IUnitOfWork unitOfWork = _unitOfWorkFactory.Create();

            int? ownerId = await unitOfWork.Trips.GetTripOwnerIdAsync(tripId);
            if (ownerId is null)
            {
                throw new TravelAppNotFoundException($"Trip {tripId} was not found.");
            }

            if (ownerId != _currentUser.UserId)
            {
                throw new TravelAppForbiddenException("You cannot modify another user's trip.");
            }

            bool cityExists = await unitOfWork.Locations.CityExistsAsync(cityId);
            if (!cityExists)
            {
                throw new TravelAppNotFoundException($"City {cityId} was not found.");
            }

            await unitOfWork.Trips.AddCityToTripAsync(tripId, cityId);
            await unitOfWork.CommitAsync();
        }

        /// <summary>Removes a city from a trip.</summary>
        public async Task RemoveCityAsync(int tripId, int cityId)
        {
            await using IUnitOfWork unitOfWork = _unitOfWorkFactory.Create();

            int? ownerId = await unitOfWork.Trips.GetTripOwnerIdAsync(tripId);
            if (ownerId is null)
            {
                throw new TravelAppNotFoundException($"Trip {tripId} was not found.");
            }

            if (ownerId != _currentUser.UserId)
            {
                throw new TravelAppForbiddenException("You cannot modify another user's trip.");
            }

            await unitOfWork.Trips.RemoveCityFromTripAsync(tripId, cityId);
            await unitOfWork.CommitAsync();
        }
    }
}
