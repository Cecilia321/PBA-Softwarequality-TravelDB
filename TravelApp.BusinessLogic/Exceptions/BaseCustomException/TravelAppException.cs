namespace TravelApp.BusinessLogic.Exceptions.BaseCustomException;

public abstract class TravelAppException : Exception
{
    /// <summary>Initializes a new instance of the TravelAppException class. </summary>
    protected TravelAppException(string message, Exception? innerException = null): base(message, innerException)
    {
    }
}