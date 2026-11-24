namespace TravelApp.BusinessLogic.Exceptions.BaseCustomException;

    public abstract class TravelAppException : Exception
    {
    protected TravelAppException(string message, Exception? innerException = null) : base(message, innerException)
        {
        }
    }
}
