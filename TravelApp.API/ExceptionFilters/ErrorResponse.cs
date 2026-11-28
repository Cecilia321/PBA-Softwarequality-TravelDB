namespace TravelApp.API.ExceptionFilters;

/// <summary>
/// Represents an error response returned by the API.
/// </summary>
public class ErrorResponse
{
    /// <summary>
    /// The required error message.
    /// </summary>
    public required string Error { get; init; }
}