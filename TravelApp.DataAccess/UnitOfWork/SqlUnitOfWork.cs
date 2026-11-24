using Microsoft.EntityFrameworkCore;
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
        private readonly IDbContextFactory<TravelDbContext> _contextFactory;

        public ILocationsRepository Locations { get; }
        public ITripRepository Trips { get; }
        public IUserRepository Users { get; }
        public IReviewRepository Reviews { get; }

        public SqlUnitOfWork(IDbContextFactory<TravelDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
            _context = _contextFactory.CreateDbContext();

            Locations = new SqlLocationsRepository(_context);
            Trips = new SqlTripRepository(_context);
            Users = new SqlUserRepository(_context);
            Reviews = new SqlReviewRepository(_context);
        }

        /// <summary>
        /// Saves all pending changes in one database transaction.
        /// </summary>
        public async Task CommitAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async ValueTask DisposeAsync()
        {
            await _context.DisposeAsync();
        }
    }
}
