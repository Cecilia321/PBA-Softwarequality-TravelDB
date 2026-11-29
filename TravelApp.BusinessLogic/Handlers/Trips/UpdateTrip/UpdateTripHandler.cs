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

        /// <summary>Initializes a new instance of the <see cref="UpdateTripHandler"/> class.</summary>
        /// <param name="trips">The trips repository.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        public UpdateTripHandler(ITripRepository trips, ICurrentUser currentUser)
        {
            _trips = trips;
            _currentUser = currentUser;
        }

        /// <summary>Updates a trip from the request.</summary>
        /// <param name="request">The updated trip details.</param>
        /// <exception cref="TravelAppValidationException">Thrown when the status is missing, a provided start date is before today, or the end date is not at least one day after the start date.</exception>
        /// <exception cref="TravelAppNotFoundException">Thrown when the trip does not exist.</exception>
        /// <exception cref="TravelAppForbiddenException">Thrown when the current user cannot update the trip.</exception>
        public async Task UpdateTripAsync(int tripId, UpdateTripRequest request)
        {
            if (request.Status is null)
            {
                throw new TravelAppValidationException("Rejsestatus skal udfyldes.");
            }

            TripStatus status = request.Status.Value;
            TripRules.VerifyStatus(status);

            if (request.StartDate is not null)
            {
                TripRules.VerifyStartDate(request.StartDate);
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
                    TripRules.RejectNoteChangesOnStartedTrip(existingTrip.StartDate);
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
                IsCompleted = status == TripStatus.Completed,
                Status = status,
                PlanNotes = string.IsNullOrWhiteSpace(request.PlanNotes) ? null : request.PlanNotes.Trim(),
                ExperienceNotes = string.IsNullOrWhiteSpace(request.ExperienceNotes) ? null : request.ExperienceNotes.Trim()
            };

            await _trips.UpdateAsync(tripId, update);
        }
    }
}
