namespace TravelApp.BusinessLogic.Interfaces
{
    /// <summary>Defines the database check used to see if SQL Server answers.</summary>
    public interface IReadinessRepository
    {
        /// <summary>Runs SELECT 1 against SQL Server.</summary>
        /// <returns>True when the database returns 1.</returns>
        Task<bool> RunSelectOneAsync();
    }
}
