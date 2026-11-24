using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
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

        /// <inheritdoc />
        public ILocationsRepository Locations { get; }

        /// <inheritdoc />
        public ITripRepository Trips { get; }

        /// <inheritdoc />
        public IUserRepository Users { get; }

        /// <inheritdoc />
        public IReviewRepository Reviews { get; }
        /// <inheritdoc />
        public IUserAccountRepository UserAccounts { get; }

        public SqlUnitOfWork(IDbContextFactory<TravelDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
            _context = _contextFactory.CreateDbContext();

            Locations = new SqlLocationsRepository(_context);
            Trips = new SqlTripRepository(_context);
            Users = new SqlUserRepository(_context);
            Reviews = new SqlReviewRepository(_context);
            UserAccounts = new SqlUserAccountRepository(_context);
        }

        /// <summary>Saves all pending changes in one database transaction.</summary>
        public async Task CommitAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException exception) when (IsDuplicateUserName(exception))
            {
                throw new TravelAppConflictException("Brugernavnet er allerede optaget.", exception);
            }
            catch (DbUpdateException exception) when (IsMissingCity(exception))
            {
                throw new TravelAppValidationException("Byen findes ikke.", exception);
            }
        }

        /// <summary>Checks whether a database exception represents a duplicate user name.</summary>
        private static bool IsDuplicateUserName(DbUpdateException exception)
        {
            if (exception.InnerException is not SqlException sqlException)
            {
                return false;
            }

            bool isDuplicateValue = sqlException.Number == 2601 || sqlException.Number == 2627;

            bool concernsUserName = sqlException.Message.Contains("UQ_UserAccount_NormalizedUserName", StringComparison.Ordinal);

            return isDuplicateValue && concernsUserName;
        }

        /// <summary>Checks whether a database exception represents a missing home city.</summary>
        private static bool IsMissingCity(DbUpdateException exception)
        {
            if (exception.InnerException is not SqlException sqlException)
            {
                return false;
            }

            bool isConstraintViolation = sqlException.Number == 547;

            bool concernsProfileCity = sqlException.Message.Contains("FK_User_City_CityId", StringComparison.Ordinal);

            return isConstraintViolation && concernsProfileCity; ;
        }

        public async ValueTask DisposeAsync()
        {
            await _context.DisposeAsync();
        }
    }
}