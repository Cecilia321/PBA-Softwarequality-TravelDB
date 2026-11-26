
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.BusinessLogic.Handlers.Trips.TripCity
{
    /// <summary>Handler for managing trip-city relationships.</summary>
    public class TripCityHandler
    {
        private readonly ILocationsRepository _locations;
        private readonly ITripRepository _trips;
        private readonly ICurrentUser _currentUser;
        private readonly ExternalCityResolver _externalCityResolver;

        /// <summary>Initializes a new instance of the <see cref="TripCityHandler"/> class.</summary>
        /// <param name="locations">The locations repository.</param>
        /// <param name="trips">The trips repository.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        /// <param name="externalCityResolver">Resolves a city from the external catalogue.</param>
        public TripCityHandler(ILocationsRepository locations, ITripRepository trips, ICurrentUser currentUser, ExternalCityResolver externalCityResolver)
        {
            _locations = locations;
            _trips = trips;
            _currentUser = currentUser;
            _externalCityResolver = externalCityResolver;
        }

        /// <summary>Adds a selected external city to a trip.</summary>
        public async Task AddCityAsync(int tripId, int externalCityId)
        {
            int? ownerId = await _trips.GetTripOwnerIdAsync(tripId);
            if (ownerId is null)
            {
                throw new TravelAppNotFoundException($"Trip {tripId} was not found.");
            }

            if (ownerId != _currentUser.UserId)
            {
                throw new TravelAppForbiddenException("You cannot modify another user's trip.");
            }

            ImportedCityDTO destination = await _externalCityResolver.ResolveAsync(externalCityId);

            City city = await _locations.FindOrCreateCityAsync(destination);

            await _trips.AddCityToTripAsync(tripId, city);
        }

        /// <summary>Removes a local city from a trip.</summary>
        public async Task RemoveCityAsync(int tripId, int cityId)
        {
            int? ownerId = await _trips.GetTripOwnerIdAsync(tripId);
            if (ownerId is null)
            {
                throw new TravelAppNotFoundException($"Trip {tripId} was not found.");
            }
            if (ownerId != _currentUser.UserId)
            {
                throw new TravelAppForbiddenException("You cannot modify another user's trip.");
            }

            await _trips.RemoveCityFromTripAsync(tripId, cityId);
        }
    }
}
