
using TravelApp.BusinessLogic.Models;

namespace TravelApp.BusinessLogic.DTOs.Trips
{
    /// <summary>Summarizes a trip for list views.</summary>
    public class TripSummaryDTO
    {
        /// <summary>Gets or sets the trip identifier.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the start date.</summary>
        public DateTime? StartDate { get; set; }
        /// <summary>Gets or sets the end date.</summary>
        public DateTime? EndDate { get; set; }

        /// <summary>Gets or sets the trip duration in days, including the start day and the end day.</summary>
        public int DurationDays { get; set; }

        /// <summary>Gets or sets a value indicating whether the trip is completed.</summary>
        public bool IsCompleted { get; set; }

        /// <summary>Gets or sets the trip status.</summary>
        public TripStatus Status { get; set; }

        /// <summary>Gets or sets the planning notes.</summary>
        public string? PlanNotes { get; set; }
        /// <summary>Gets or sets the experience notes.</summary>
        public string? ExperienceNotes { get; set; }

        public int UserId { get; set; }

        /// <summary>Gets or sets the cities on the trip.</summary>
        public List<TripCitySummaryDTO> Cities { get; set; } = [];

    }
}
