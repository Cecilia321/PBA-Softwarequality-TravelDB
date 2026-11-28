
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Trips.TripCity
{
    /// <summary>Handler for managing trip-city relationships.</summary>
    public class TripCityHandler
    {
        private readonly ITripRepository _trips;
        private readonly ICurrentUser _currentUser;
        private readonly GetExternalCityAndCountryHandler _getCityAndCountryHandler;

        /// <summary>Initializes a new instance of the <see cref="TripCityHandler"/> class.</summary>
        /// <param name="trips">The trips repository.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        /// <param name="getCityAndCountryHandler">Resolves a city from the external catalogue.</param>
        public TripCityHandler(ITripRepository trips, ICurrentUser currentUser, GetExternalCityAndCountryHandler getCityAndCountryHandler)
        {
            _trips = trips;
            _currentUser = currentUser;
            _getCityAndCountryHandler = getCityAndCountryHandler;
        }

        /// <summary>Adds a selected external city to a trip.</summary>
        public async Task AddCityAsync(int tripId, int externalCityId)
        {
            const int maximumDestinations = 100;
            AddTripPrepInfoDTO? trip = await _trips.GetAddTripPrepInfoAsync(tripId);

            if (trip is null)
            {
                throw new TravelAppNotFoundException($"Trip {tripId} was not found.");
            }

            AccessRules.RequireCurrentUserIsOwnerOrAdmin(_currentUser, trip.OwnerId, "You cannot modify another user's trip.");

            bool tripHasMaximumDestinations = trip.CityCount >= maximumDestinations;

            if (tripHasMaximumDestinations)
            {
                throw new TravelAppValidationException("En rejse kan højst have 100 destinationer.");
            }

            ImportedCityDTO destination = await _getCityAndCountryHandler.GetExternalCityAndCountryFromId(externalCityId);

            await _trips.AddCityToTripAsync(tripId, destination);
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
