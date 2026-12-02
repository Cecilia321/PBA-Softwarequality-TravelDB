using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Trips.TripCity;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Trips.GetTrip
{
    /// <summary>Returns the details of a single trip.</summary>
    public class GetTripHandler
    {
        private readonly ITripRepository _trips;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new instance of the <see cref="GetTripHandler"/> class.</summary>
        /// <param name="trips">The trips repository.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        public GetTripHandler(ITripRepository trips, ICurrentUser currentUser)
        {
            _trips = trips;
            _currentUser = currentUser;
        }

        /// <summary>Returns the trip with the specified identifier.</summary>
        /// <param name="tripId">The trip identifier.</param>
        /// <returns>The trip details.</returns>
        /// <exception cref="TravelAppNotFoundException">Thrown when the trip does not exist.</exception>
        /// <exception cref="TravelAppForbiddenException">Thrown when the current user cannot view the trip.</exception>
        public async Task<GetTripResponse> GetTripAsync(int tripId)
        {
            int? ownerId = await _trips.GetTripOwnerIdAsync(tripId);
            if (ownerId is null)
            {
                throw new TravelAppNotFoundException($"Rejse {tripId} blev ikke fundet.");
            }

            AccessRules.RequireCurrentUserIsOwnerOrAdmin(_currentUser, ownerId.Value, "Du kan ikke se en anden brugers rejse.");

            TripDetailsDTO? trip = await _trips.GetDetailsAsync(tripId);
            if (trip is null)
            {
                throw new TravelAppNotFoundException($"Rejse {tripId} blev ikke fundet.");
            }

            int durationDays = TripRules.CountInclusiveDurationDays(trip.StartDate, trip.EndDate);

            return new GetTripResponse
            {
                Id = trip.Id,
                StartDate = trip.StartDate,
                EndDate = trip.EndDate,
                DurationDays = durationDays,
                IsCompleted = trip.IsCompleted,
                Status = trip.Status,
                PlanNotes = trip.PlanNotes,
                ExperienceNotes = trip.ExperienceNotes,

                Cities = trip.Cities.Select(city => new GetTripCityResponse
                {
                    Id = city.Id,
                    City = city.City,
                    Country = city.Country,
                    Continent = city.Continent
                }).ToList()
            };
        }
    }
}
