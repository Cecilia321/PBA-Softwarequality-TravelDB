using TravelApp.BusinessLogic.DTOs.Accounts;

namespace TravelApp.BusinessLogic.Interfaces;

public interface IUserAccountRepository
{
    Task<LoginAccount?> FindAsync(string normalizedUserName);
    Task<int> CreateAsync(NewAccount account);
}