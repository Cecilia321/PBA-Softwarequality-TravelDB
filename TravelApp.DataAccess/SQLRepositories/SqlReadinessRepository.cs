using Microsoft.EntityFrameworkCore;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.DataAccess.Data;

namespace TravelApp.DataAccess.SQLRepositories
{
    /// <summary>Runs the readiness check against SQL Server.</summary>
    public class SqlReadinessRepository : IReadinessRepository
    {
        private readonly TravelDbContext _context;

        /// <summary>Initializes a new instance of the <see cref="SqlReadinessRepository"/> class.</summary>
        /// <param name="context">The Entity Framework Core context connected to SQL Server.</param>
        public SqlReadinessRepository(TravelDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public async Task<bool> RunSelectOneAsync()
        {
            int returnedValue = await _context.Database.SqlQueryRaw<int>("SELECT 1 AS Value").SingleAsync();
            bool databaseResponded = returnedValue == 1;

            return databaseResponded;
        }
    }
}
