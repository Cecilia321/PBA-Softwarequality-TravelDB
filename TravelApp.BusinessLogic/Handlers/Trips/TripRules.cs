using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;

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
}
