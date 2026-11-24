namespace TravelApp.API.ExceptionFilters;

/// <summary> Represents an error response. </summary>
public class ErrorResponse
{
    public required string Error { get; init; }
}