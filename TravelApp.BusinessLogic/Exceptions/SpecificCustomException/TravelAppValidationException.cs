using TravelApp.BusinessLogic.Exceptions.BaseCustomException;

namespace TravelApp.BusinessLogic.Exceptions.SpecificCustomException;

    public sealed class TravelAppValidationException : TravelAppException
    {
    public TravelAppValidationException(string message, Exception? innerException = null) : base(message, innerException)
        {
        }
    }
}
