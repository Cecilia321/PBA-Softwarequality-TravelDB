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
        /// <exception cref="TravelAppValidationException">Thrown when no field is provided, the start date is after the end date, or the notes are empty.</exception>
        /// <exception cref="TravelAppNotFoundException">Thrown when the trip does not exist.</exception>
        /// <exception cref="TravelAppForbiddenException">Thrown when the current user cannot update the trip.</exception>
        public async Task UpdateTripAsync(int tripId, UpdateTripRequest request)
        {
            if (request.StartDate is null
                && request.EndDate is null
                && request.IsCompleted is null
                && request.Status is null
                && request.PlanNotes is null
                && request.ExperienceNotes is null)
            {
                throw new TravelAppValidationException("Mindst ét felt skal udfyldes.");
            }

            if (request.Status is not null)
            {
                TripRules.VerifyStatus(request.Status.Value);
            }

            if (request.StartDate is not null)
            {
                TripRules.VerifyStartDate(request.StartDate);
            }

            if (request.PlanNotes is not null && string.IsNullOrWhiteSpace(request.PlanNotes))
            {
                throw new TravelAppValidationException("Planlægningsnoterne må ikke være tomme.");
            }

            if (request.ExperienceNotes is not null && string.IsNullOrWhiteSpace(request.ExperienceNotes))
            {
                throw new TravelAppValidationException("Oplevelsesnoterne må ikke være tomme.");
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

            bool? isCompleted = request.Status is null
                ? request.IsCompleted
                : request.Status == TripStatus.Completed;

            UpdateTripDTO update = new UpdateTripDTO
            {
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                IsCompleted = isCompleted,
                Status = request.Status,
                PlanNotes = request.PlanNotes?.Trim(),
                ExperienceNotes = request.ExperienceNotes?.Trim()
            };

            await _trips.UpdateAsync(tripId, update);
        }
    }
}
