using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.BusinessLogic.Handlers.Trips;

/// <summary> Rules that apply to a trip. </summary>
public static class TripRules
{
    /// <summary>
    /// The maximum number of destinations on a trip.
    /// </summary>
    public const int MaximumDestinations = 100;

    /// <summary>Throws when the destination count is above <see cref="MaximumDestinations"/>.</summary>
    /// <param name="destinationCount">The number of destinations the trip would have.</param>
    /// <exception cref="TravelAppValidationException">Thrown when the trip would have more than <see cref="MaximumDestinations"/> destinations.</exception>
    public static void VerifyCount(int destinationCount)
    {
        if (destinationCount > MaximumDestinations)
        {
            throw new TravelAppValidationException($"En rejse kan højst have {MaximumDestinations} destinationer.");
        }
    }

    /// <summary>Throws when the start date is missing or before today in UTC.</summary>
    /// <param name="startDate">The trip start date.</param>
    /// <exception cref="TravelAppValidationException">Thrown when the start date is missing or before today.</exception>
    public static void VerifyStartDate(DateTime? startDate)
    {
        bool startDateNotProvided = startDate is null;

        if (startDateNotProvided)
        {
            throw new TravelAppValidationException("Startdatoen skal udfyldes.");
        }

        DateOnly startDay = DateOnly.FromDateTime(startDate!.Value);
        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);
        bool startDateIsBeforeToday = startDay < today;

        if (startDateIsBeforeToday)
        {
            throw new TravelAppValidationException("Startdatoen skal være dags dato eller senere.");
        }
    }

    /// <summary>Throws when the end date is missing or less than one day after the start date.</summary>
    /// <param name="startDate">The trip start date.</param>
    /// <param name="endDate">The trip end date.</param>
    /// <exception cref="TravelAppValidationException">Thrown when the end date is missing or not at least one day after the start date.</exception>
    public static void VerifyEndDate(DateTime? startDate, DateTime? endDate)
    {
        bool endDateNotProvided = endDate is null;

        if (endDateNotProvided)
        {
            throw new TravelAppValidationException("Slutdatoen skal udfyldes.");
        }

        bool startDateNotProvided = startDate is null;

        if (startDateNotProvided)
        {
            throw new TravelAppValidationException("Startdatoen skal udfyldes.");
        }

        bool endDateIsNotAtLeastOneDayAfterStart = endDate < startDate.Value.AddDays(1);

        if (endDateIsNotAtLeastOneDayAfterStart)
        {
            throw new TravelAppValidationException("Slutdatoen skal være mindst én dag efter startdatoen.");
        }
    }

    /// <summary>Throws when notes are changed on a trip whose start date is already in the past.</summary>
    /// <param name="startDate">The trip start date already stored.</param>
    /// <exception cref="TravelAppValidationException">Thrown when the trip has already started.</exception>
    public static void RejectNoteChangesOnStartedTrip(DateTime? startDate)
    {
        if (startDate is null)
        {
            return;
        }

        DateOnly startDay = DateOnly.FromDateTime(startDate.Value);
        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);
        bool tripHasAlreadyStarted = startDay < today;

        if (tripHasAlreadyStarted)
        {
            throw new TravelAppValidationException("Noter kan ikke ændres på en rejse, der er startet.");
        }
    }

    /// <summary>Throws when the status is not planned, started, or completed.</summary>
    /// <param name="status">The trip status.</param>
    /// <exception cref="TravelAppValidationException">Thrown when the status is unknown.</exception>
    public static void VerifyStatus(TripStatus status)
    {
        bool statusIsUnknown = Enum.IsDefined(status) is false;

        if (statusIsUnknown)
        {
            throw new TravelAppValidationException("Rejsestatus skal være planlagt, startet eller gennemført.");
        }
    }
}
