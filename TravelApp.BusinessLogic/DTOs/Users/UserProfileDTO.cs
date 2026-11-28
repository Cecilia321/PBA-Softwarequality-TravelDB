namespace TravelApp.BusinessLogic.DTOs.Users
{
    public class UserProfileDTO
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int? Age { get; set; }
        public string HomeCity { get; set; } = string.Empty;
        public string HomeCountry { get; set; } = string.Empty;
        public DateTime MemberSince { get; set; }
        public int CompletedTrips { get; set; }
        public int PlannedTrips { get; set; }
        public int VisitedCountryCount { get; set; }
    }
}