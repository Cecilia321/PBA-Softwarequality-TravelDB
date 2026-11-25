using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.BusinessLogic.Interfaces;

/// <summary>Defines database operations for user accounts.</summary>
public interface IUserAccountRepository
{
    /// <summary>Retrieves the account associated with a normalized user name.</summary>
    Task<LoginAccount?> FindAsync(string normalizedUserName);

    /// <summary>Marks a new user profile and account for insertion.</summary>
    User Create(NewAccount account);
}