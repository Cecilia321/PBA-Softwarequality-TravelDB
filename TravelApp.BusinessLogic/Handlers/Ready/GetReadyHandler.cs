using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Ready
{
    /// <summary>Handles the readiness check.</summary>
    public class GetReadyHandler
    {
        private readonly IReadinessRepository _readinessRepository;

        /// <summary>Initializes a new GetReadyHandler instance.</summary>
        /// <param name="readinessRepository">The repository that runs the database check.</param>
        public GetReadyHandler(IReadinessRepository readinessRepository)
        {
            _readinessRepository = readinessRepository;
        }

        /// <summary>Runs the database check.</summary>
        /// <returns>True when SQL Server returns 1.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the check does not return 1.</exception>
        public async Task<bool> ExecuteAsync()
        {
            bool databaseResponded = await _readinessRepository.RunSelectOneAsync();

            if (!databaseResponded)
            {
                throw new InvalidOperationException("Database check did not return 1.");
            }

            return databaseResponded;
        }
    }
}
