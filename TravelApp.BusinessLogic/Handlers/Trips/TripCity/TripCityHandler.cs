
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.UnitOfWork_Interfaces;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.BusinessLogic.Handlers.Trips.TripCity
{
    /// <summary>Handler for managing trip-city relationships.</summary>
    public class TripCityHandler
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly ICurrentUser _currentUser;
        private readonly ExternalCityResolver _externalCityResolver;

        /// <summary>Initializes a new instance of the <see cref="TripCityHandler"/> class.</summary>
        /// <param name="unitOfWorkFactory">The unit of work factory.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        public TripCityHandler(IUnitOfWorkFactory unitOfWorkFactory, ICurrentUser currentUser, ExternalCityResolver externalCityResolver)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _currentUser = currentUser;
            _externalCityResolver = externalCityResolver;
        }

        /// <summary>Adds a selected external city to a trip.</summary>
        public async Task AddCityAsync(int tripId, int externalCityId)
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

            ImportedCityDTO destination = await _externalCityResolver.ResolveAsync(externalCityId);

            City city = await unitOfWork.Locations.FindOrCreateCityAsync(destination);

            await unitOfWork.Trips.AddCityToTripAsync(tripId, city);

            await unitOfWork.CommitAsync();
        }

        /// <summary>Removes a local city from a trip.</summary>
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
