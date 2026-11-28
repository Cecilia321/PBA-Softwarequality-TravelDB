namespace TravelApp.BusinessLogic.DTOs.Trips
{
    /// <summary>Owner and destination count needed before a city is added to a trip.</summary>
    public class AddTripPrepInfoDTO
    {
        /// <summary>Gets or sets the trip owner's user identifier.</summary>
        public int OwnerId { get; set; }

        /// <summary>Gets or sets the number of cities already on the trip.</summary>
        public int CityCount { get; set; }
    }
}
