using TravelApp.BusinessLogic.Exceptions.BaseCustomException;

namespace TravelApp.BusinessLogic.Exceptions.SpecificCustomException;

public sealed class TravelAppConflictException : TravelAppException
{
    /// <summary>Initializes a new instance of the TravelAppConflictException class. </summary>
    public TravelAppConflictException(string message, Exception? innerException = null) : base(message, innerException)
    {
    }
}