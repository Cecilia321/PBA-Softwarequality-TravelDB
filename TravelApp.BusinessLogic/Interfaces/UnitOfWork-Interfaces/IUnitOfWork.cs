using TravelApp.BusinessLogic.Interfaces.Repository_Interfaces;

namespace TravelApp.BusinessLogic.Interfaces
{
    /// <summary>
    /// Provides repositories that share one persistence context
    /// and a common commit boundary.
    /// </summary>
    public interface IUnitOfWork : IAsyncDisposable
    {
        /// <summary>Provides access to the locations repository.</summary>
        ILocationsRepository Locations { get; }

        /// <summary>Provides access to the trips repository.</summary>
        ITripRepository Trips { get; }

        /// <summary>Provides access to the users repository.</summary>
        IUserRepository Users { get; }

        /// <summary>Provides access to the reviews repository.</summary>
        IReviewRepository Reviews { get; }

        /// <summary>Provides access to the user accounts repository.</summary>
        IUserAccountRepository UserAccounts { get; }

        /// <summary>Saves all pending changes.</summary>
        Task CommitAsync();
    }
}