using TravelApp.BusinessLogic.Exceptions.BaseCustomException;

namespace TravelApp.BusinessLogic.Exceptions.SpecificCustomException;

public sealed class TravelAppValidationException : TravelAppException
{
    /// <summary>Initializes a new instance of the TravelAppValidationException class. </summary>
    public TravelAppValidationException(string message, Exception? innerException = null) : base(message, innerException)
    {
    }
}