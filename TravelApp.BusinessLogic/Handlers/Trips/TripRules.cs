using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.BusinessLogic.Handlers.Trips;

/// <summary> Rules that apply to a trip. </summary>
public static class TripRules
{
    /// <summary>
    /// The maximum number of destinations on a trip.
    /// </summary>
    public const int MaximumDestinations = 200;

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

    /// <summary>Throws when a provided start date is before today. A missing start date is allowed.</summary>
    /// <param name="startDate">The trip start date.</param>
    /// <param name="today">Today's date, supplied by the caller.</param>
    /// <exception cref="TravelAppValidationException">Thrown when the start date is before today.</exception>
    public static void VerifyStartDate(DateTime? startDate, DateOnly today)
    {
        if (startDate is null)
        {
            return;
        }

        DateOnly startDay = DateOnly.FromDateTime(startDate.Value);
        bool startDateIsBeforeToday = startDay < today;

        if (startDateIsBeforeToday)
        {
            throw new TravelAppValidationException("Startdatoen skal være dags dato eller senere.");
        }
    }

    /// <summary>Throws when both dates are provided and the end date is less than one day after the start date. A missing date is allowed.</summary>
    /// <param name="startDate">The trip start date.</param>
    /// <param name="endDate">The trip end date.</param>
    /// <exception cref="TravelAppValidationException">Thrown when the end date is not at least one day after the start date.</exception>
    public static void VerifyEndDate(DateTime? startDate, DateTime? endDate)
    {
        if (startDate is null || endDate is null)
        {
            return;
        }

        bool endDateIsNotAtLeastOneDayAfterStart = endDate < startDate.Value.AddDays(1);

        if (endDateIsNotAtLeastOneDayAfterStart)
        {
            throw new TravelAppValidationException("Slutdatoen skal være mindst én dag efter startdatoen.");
        }
    }

    /// <summary>Throws when notes are changed on a trip whose start date is already in the past.</summary>
    /// <param name="startDate">The trip start date already stored.</param>
    /// <param name="today">Today's date, supplied by the caller.</param>
    /// <exception cref="TravelAppValidationException">Thrown when the trip has already started.</exception>
    public static void RejectNoteChangesOnStartedTrip(DateTime? startDate, DateOnly today)
    {
        if (startDate is null)
        {
            return;
        }

        DateOnly startDay = DateOnly.FromDateTime(startDate.Value);
        bool tripHasAlreadyStarted = startDay < today;

        if (tripHasAlreadyStarted)
        {
            throw new TravelAppValidationException("Noter kan ikke ændres på en rejse, der er startet.");
        }
    }

    /// <summary>Counts the trip duration in days, including both the start day and the end day.</summary>
    /// <param name="startDate">The trip start date.</param>
    /// <param name="endDate">The trip end date.</param>
    /// <returns>The number of inclusive days, or 0 when a date is missing.</returns>
    public static int CountInclusiveDurationDays(DateTime? startDate, DateTime? endDate)
    {
        if (startDate is null || endDate is null)
        {
            return 0;
        }

        DateOnly startDay = DateOnly.FromDateTime(startDate.Value);
        DateOnly endDay = DateOnly.FromDateTime(endDate.Value);
        int durationDays = endDay.DayNumber - startDay.DayNumber + 1;

        return durationDays;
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

    /// <summary>Returns planned when status is missing at creation; otherwise verifies the given status.</summary>
    /// <param name="status">The trip status, or null when it was not provided at creation.</param>
    /// <returns>The given status, or planned when it is missing.</returns>
    /// <exception cref="TravelAppValidationException">Thrown when the status is unknown.</exception>
    public static TripStatus StatusForCreate(TripStatus? status)
    {
        TripStatus createdStatus = status ?? TripStatus.Planned;
        VerifyStatus(createdStatus);

        return createdStatus;
    }
}
