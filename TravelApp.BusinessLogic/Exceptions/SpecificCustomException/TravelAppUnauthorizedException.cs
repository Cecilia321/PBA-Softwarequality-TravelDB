using TravelApp.BusinessLogic.Exceptions.BaseCustomException;

namespace TravelApp.BusinessLogic.Exceptions.SpecificCustomException;

/// <summary>Thrown when authentication fails because credentials are invalid.</summary>
public sealed class TravelAppUnauthorizedException : TravelAppException
{
    /// <summary>Initializes a new instance with the specified message.</summary>
    /// <param name="errorMessage">The error message.</param>
    public TravelAppUnauthorizedException(string errorMessage) : base(errorMessage)
    {
    }
}