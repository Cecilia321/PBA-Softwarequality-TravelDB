using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Handlers.Trips;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;
namespace TravelApp.BusinessLogic.Handlers.Trips.CreateTrip
{
    /// <summary>Creates a trip for the current user.</summary>
    public class CreateTripHandler
    {
        private readonly IUserRepository _users;
        private readonly ITripRepository _trips;
        private readonly ICurrentUser _currentUser;
        private readonly GetExternalCityAndCountryHandler _cities;
        private readonly TimeProvider _clock;

        /// <summary>Initializes a new instance of the <see cref="CreateTripHandler"/> class.</summary>
        /// <param name="users">The users repository.</param>
        /// <param name="trips">The trips repository.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        /// <param name="cities">Resolves destinations from the external catalogue.</param>
        /// <param name="clock">The clock used to decide what "today" is in UTC.</param>
        public CreateTripHandler(IUserRepository users, ITripRepository trips, ICurrentUser currentUser, GetExternalCityAndCountryHandler cities, TimeProvider clock)
        {
            _users = users;
            _trips = trips;
            _currentUser = currentUser;
            _cities = cities;
            _clock = clock;
        }

        /// <summary>Creates a trip from the request.</summary>
        /// <param name="request">The trip details to create.</param>
        /// <returns>The created trip identifier.</returns>
        /// <exception cref="TravelAppValidationException">Thrown when the status is unknown, a provided start date is before today, the end date is not at least one day after the start date, or the trip has more than 100 destinations.</exception>
        /// <exception cref="TravelAppNotFoundException">Thrown when the current user does not exist.</exception>
        public async Task<CreateTripDTO> CreateTripAsync(CreateTripRequest request)
        {
            List<int> externalCityIds = request.ExternalCityIds ?? new List<int>();

            TripStatus status = TripRules.StatusForCreate(request.Status);
            DateOnly today = DateOnly.FromDateTime(_clock.GetUtcNow().UtcDateTime);
            TripRules.VerifyStartDate(request.StartDate, today);
            TripRules.VerifyEndDate(request.StartDate, request.EndDate);
            TripRules.VerifyCount(externalCityIds.Count);

            bool userExists = await _users.UserExistsAsync(_currentUser.UserId);
            if (userExists is false)
            {
                throw new TravelAppNotFoundException("Den aktuelle bruger blev ikke fundet.");
            }

            CreateTripDTO trip = new CreateTripDTO
            {
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                PlanNotes = string.IsNullOrWhiteSpace(request.PlanNotes) ? null : request.PlanNotes.Trim(),
                ExperienceNotes = string.IsNullOrWhiteSpace(request.ExperienceNotes) ? null : request.ExperienceNotes.Trim(),
                IsCompleted = status == TripStatus.Completed,
                Status = status
            };

            List<ImportedCityDTO> destinations = new List<ImportedCityDTO>();

            foreach (int externalCityId in externalCityIds)
            {
                ImportedCityDTO destination = await _cities.GetExternalCityAndCountryFromId(externalCityId);
                destinations.Add(destination);
            }

            trip.Id = await _trips.CreateTripForUserAndAddCitiesInATranscationAsync(trip, _currentUser.UserId, destinations);

            return trip;
        }
    }
}
