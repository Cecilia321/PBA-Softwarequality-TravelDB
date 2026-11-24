using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.Repository_Interfaces;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.DataAccess.UnitOfWork
{
    /// <summary>
    /// Coordinates repositories using a shared EF Core DbContext.
    /// </summary>
    public class SqlUnitOfWork : IUnitOfWork
    {
        private readonly TravelDbContext _context;

        public ILocationsRepository Locations { get; }
        public ITripRepository Trips { get; }
        public IUserRepository Users { get; }
        public IReviewRepository Reviews { get; }

        public SqlUnitOfWork(TravelDbContext context,
            ILocationsRepository locations,
            ITripRepository trips,
            IUserRepository users,
            IReviewRepository reviews
            )
        {
            _context = context;

            Locations = new SqlLocationsRepository(context);
            Trips = new SqlTripRepository(context);
            Users = new SqlUserRepository(context);
            Reviews = new SqlReviewRepository(context);
        }

        /// <summary>
        /// Saves all pending changes in one database transaction.
        /// </summary>
        public async Task CommitAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
