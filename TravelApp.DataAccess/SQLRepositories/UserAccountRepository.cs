using Microsoft.EntityFrameworkCore;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;

namespace TravelApp.DataAccess.SQLRepositories;

/// <summary>Provides SQL Server database operations for user accounts.</summary>
public class SqlUserAccountRepository(TravelDbContext db) : IUserAccountRepository
{
    /// <inheritdoc />
    public Task<LoginAccount?> FindAsync(string normalizedUserName)
    {
        return db.UserAccounts.AsNoTracking().Where(account => account.NormalizedUserName == normalizedUserName)
            .Select(account => new LoginAccount(account.TravelUserId, account.UserName,account.PasswordHash)).SingleOrDefaultAsync();
    }

    /// <inheritdoc />
    public User Create(NewAccount account)
    {
        var profile = new User
        {
            FirstName = account.FirstName,
            LastName = account.LastName,
            Birthday = account.Birthday,
            CreatedAt = account.CreatedAt,
            CityId = account.CityId
        };

        var userAccount = new UserAccount
        {
            TravelUser = profile,
            UserName = account.UserName,
            NormalizedUserName = account.NormalizedUserName,
            PasswordHash = account.PasswordHash
        };

        db.UserAccounts.Add(userAccount);

        return profile;
    }
}