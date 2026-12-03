using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Handlers.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.BusinessLogic.Handlers.Trips.UpdateTrip
{
    /// <summary>Updates the details of a trip.</summary>
    public class UpdateTripHandler
    {
        private readonly ITripRepository _trips;
        private readonly ICurrentUser _currentUser;
        private readonly TimeProvider _clock;

        /// <summary>Initializes a new instance of the <see cref="UpdateTripHandler"/> class.</summary>
        /// <param name="trips">The trips repository.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        /// <param name="clock">The clock used to decide what "today" is in UTC.</param>
        public UpdateTripHandler(ITripRepository trips, ICurrentUser currentUser, TimeProvider clock)
        {
            _trips = trips;
            _currentUser = currentUser;
            _clock = clock;
        }

        /// <summary>Updates a trip from the request.</summary>
        /// <param name="request">The updated trip details.</param>
        /// <exception cref="TravelAppValidationException">Thrown when a provided status is unknown, a provided start date is before today, or the end date is not at least one day after the start date.</exception>
        /// <exception cref="TravelAppNotFoundException">Thrown when the trip does not exist.</exception>
        /// <exception cref="TravelAppForbiddenException">Thrown when the current user cannot update the trip.</exception>
        public async Task UpdateTripAsync(int tripId, UpdateTripRequest request)
        {
            bool? isCompleted = null;
            if (request.Status is not null)
            {
                TripRules.VerifyStatus(request.Status.Value);
                isCompleted = request.Status == TripStatus.Completed;
            }

            DateOnly today = DateOnly.FromDateTime(_clock.GetUtcNow().UtcDateTime);

            if (request.StartDate is not null)
            {
                TripRules.VerifyStartDate(request.StartDate, today);
            }

            int? ownerId = await _trips.GetTripOwnerIdAsync(tripId);
            if (ownerId is null)
            {
                throw new TravelAppNotFoundException($"Rejse {tripId} blev ikke fundet.");
            }

            AccessRules.RequireCurrentUserIsOwnerOrAdmin(_currentUser, ownerId.Value, "Du kan ikke opdatere en anden brugers rejse.");

            bool notesAreChanging = request.PlanNotes is not null || request.ExperienceNotes is not null;
            bool tripDateIsChanging = request.StartDate is not null || request.EndDate is not null;

            if (notesAreChanging || tripDateIsChanging)
            {
                TripDetailsDTO? existingTrip = await _trips.GetDetailsAsync(tripId);

                if (existingTrip is null)
                {
                    throw new TravelAppNotFoundException($"Rejse {tripId} blev ikke fundet.");
                }

                if (notesAreChanging)
                {
                    TripRules.RejectNoteChangesOnStartedTrip(existingTrip.StartDate, today);
                }

                if (tripDateIsChanging)
                {
                    DateTime? startDate = request.StartDate ?? existingTrip.StartDate;
                    DateTime? endDate = request.EndDate ?? existingTrip.EndDate;

                    TripRules.VerifyEndDate(startDate, endDate);
                }
            }

            UpdateTripDTO update = new UpdateTripDTO
            {
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                IsCompleted = isCompleted,
                Status = request.Status,
                PlanNotes = string.IsNullOrWhiteSpace(request.PlanNotes) ? null : request.PlanNotes.Trim(),
                ExperienceNotes = string.IsNullOrWhiteSpace(request.ExperienceNotes) ? null : request.ExperienceNotes.Trim()
            };

            await _trips.UpdateAsync(tripId, update);
        }
    }
}
