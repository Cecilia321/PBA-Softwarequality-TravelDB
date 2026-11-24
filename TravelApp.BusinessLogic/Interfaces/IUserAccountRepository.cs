using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.BusinessLogic.Interfaces;

/// <summary>Defines database operations for user accounts.</summary>
public interface IUserAccountRepository
{
    /// <summary>Retrieves the account associated with a normalized user name.</summary>
    /// <param name="normalizedUserName">The normalized user name.</param>
    /// <returns>The login account, or null if the account does not exist.</returns>
    Task<LoginAccount?> FindAsync(string normalizedUserName);

    /// <summary>Marks a new user profile and account for insertion.</summary>
    /// <param name="account">The profile and account details.</param>
    /// <returns>The user profile whose identifier is assigned when changes are committed.</returns>
    User Create(NewAccount account);
}