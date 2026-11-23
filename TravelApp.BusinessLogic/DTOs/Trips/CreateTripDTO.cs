namespace TravelApp.BusinessLogic.DTOs.Trips
{
    public class CreateTripDTO
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? PlanNotes { get; set; }
        public bool IsCompleted { get; set; }
    }
}