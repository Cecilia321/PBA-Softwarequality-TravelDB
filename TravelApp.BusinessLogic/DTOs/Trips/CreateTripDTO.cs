using TravelApp.BusinessLogic.Models;

namespace TravelApp.BusinessLogic.DTOs.Trips
{
    public class CreateTripDTO
    {
        public int Id { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? PlanNotes { get; set; }
        public string? ExperienceNotes { get; set; }
        public bool IsCompleted { get; set; }
        public TripStatus Status { get; set; }
    }
}