using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Trips;
using TravelApp.BusinessLogic.Handlers.Trips.TripCity;
using TravelApp.BusinessLogic.Interfaces;
namespace TravelApp.BusinessLogic.Handlers.Trips.CreateTrip
{
    /// <summary>Creates a trip for the current user.</summary>
    public class CreateTripHandler
    {
        private readonly IUserRepository _users;
        private readonly ITripRepository _trips;
        private readonly ICurrentUser _currentUser;
        private readonly TripCityHandler _tripCities;

        /// <summary>Initializes a new instance of the <see cref="CreateTripHandler"/> class.</summary>
        /// <param name="users">The users repository.</param>
        /// <param name="trips">The trips repository.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        /// <param name="tripCities">Adds destinations to the created trip.</param>
        public CreateTripHandler(IUserRepository users, ITripRepository trips, ICurrentUser currentUser, TripCityHandler tripCities)
        {
            _users = users;
            _trips = trips;
            _currentUser = currentUser;
            _tripCities = tripCities;
        }

        /// <summary>Creates a trip from the request.</summary>
        /// <param name="request">The trip details to create.</param>
        /// <returns>The created trip identifier.</returns>
        /// <exception cref="TravelAppValidationException">Thrown when the start date is after the end date, the notes are empty, or the trip has more than 100 destinations.</exception>
        /// <exception cref="TravelAppNotFoundException">Thrown when the current user does not exist.</exception>
        public async Task<CreateTripDTO> CreateTripAsync(CreateTripRequest request)
        {
            List<int> externalCityIds = request.ExternalCityIds ?? new List<int>();

            TripRules.VerifyStartDate(request.StartDate);

            if (request.StartDate > request.EndDate)
            {
                throw new TravelAppValidationException("Start date cannot be after end date.");
            }

            if (request.PlanNotes is not null && string.IsNullOrWhiteSpace(request.PlanNotes))
            {
                throw new TravelAppValidationException("Trip plan notes cannot be empty.");
            }

            if (request.ExperienceNotes is not null && string.IsNullOrWhiteSpace(request.ExperienceNotes))
            {
                throw new TravelAppValidationException("Trip experience notes cannot be empty.");
            }

            TripRules.VerifyCount(externalCityIds.Count);

            bool userExists = await _users.UserExistsAsync(_currentUser.UserId);
            if (userExists is false)
            {
                throw new TravelAppNotFoundException("The current user was not found.");
            }

            CreateTripDTO trip = new CreateTripDTO
            {
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                PlanNotes = request.PlanNotes?.Trim(),
                ExperienceNotes = request.ExperienceNotes?.Trim(),
                IsCompleted = false
            };

            int tripId = await _trips.CreateTripForUserAsync(trip, _currentUser.UserId);

            foreach (int externalCityId in externalCityIds)
            {
                await _tripCities.AddCityAsync(tripId, externalCityId);
            }

            trip.Id = tripId;

            return trip;
        }
    }
}
