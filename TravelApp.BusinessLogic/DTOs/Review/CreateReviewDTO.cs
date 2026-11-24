namespace TravelApp.BusinessLogic.DTOs.Reviews
{
    public class CreateReviewDTO
    {
        public string Content { get; set; } = string.Empty;

        public byte Stars { get; set; }
    }
}