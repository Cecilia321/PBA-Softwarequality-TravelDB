using System.ComponentModel.DataAnnotations;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.BusinessLogic.Handlers.Trips.CreateTrip
{
    /// <summary>Request to create a trip.</summary>
    public class CreateTripRequest
    {
        /// <summary>Gets or sets the trip status. Planned, Started, or Completed.</summary>
        public TripStatus? Status { get; set; }

        /// <summary>Gets or sets the start date.</summary>
        public DateTime? StartDate { get; set; }
        /// <summary>Gets or sets the end date.</summary>
        public DateTime? EndDate { get; set; }

        /// <summary>Gets or sets the planning notes.</summary>
        [StringLength(1024)]
        public string? PlanNotes { get; set; }

        /// <summary>Gets or sets the experience notes.</summary>
        [StringLength(1024)]
        public string? ExperienceNotes { get; set; }

        /// <summary>Gets or sets the external city identifiers to add as destinations.</summary>
        public List<int> ExternalCityIds { get; set; } = new List<int>();
    }
}
