using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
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
            .Select(account => new LoginAccount(account.TravelUserId, account.UserName, account.PasswordHash, account.IsAdmin)).SingleOrDefaultAsync();
    }

    /// <inheritdoc />
    public async Task<User> CreateAsync(NewAccount account)
    {
        City city = await SqlQueryBuilder.FindOrCreateCityAsync(db, account.HomeCity);

        var profile = new User
        {
            FirstName = account.FirstName,
            LastName = account.LastName,
            Birthday = account.Birthday,
            CreatedAt = account.CreatedAt,
            City = city
        };

        var userAccount = new UserAccount
        {
            TravelUser = profile,
            UserName = account.UserName,
            NormalizedUserName = account.NormalizedUserName,
            PasswordHash = account.PasswordHash,
            IsAdmin = false
        };

        db.UserAccounts.Add(userAccount);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (IsDuplicateUserName(exception))
        {
            throw new TravelAppConflictException("Brugernavnet er allerede optaget.", exception);
        }
        catch (DbUpdateException exception) when (IsMissingCity(exception))
        {
            throw new TravelAppValidationException("Byen findes ikke.", exception);
        }

        return profile;
    }

    /// <summary>Checks whether a database exception represents a duplicate user name.</summary>
    private static bool IsDuplicateUserName(DbUpdateException exception)
    {
        if (exception.InnerException is not SqlException sqlException)
        {
            return false;
        }

        bool isDuplicateValue = sqlException.Number == 2601 || sqlException.Number == 2627;
        bool isNormalizedUserNameAlreadyUsed = sqlException.Message.Contains("UQ_UserAccount_NormalizedUserName", StringComparison.Ordinal);

        return isDuplicateValue && isNormalizedUserNameAlreadyUsed;
    }

    /// <summary>Checks whether a database exception represents a missing home city.</summary>
    private static bool IsMissingCity(DbUpdateException exception)
    {
        if (exception.InnerException is not SqlException sqlException)
        {
            return false;
        }

        bool isConstraintViolation = sqlException.Number == 547;
        bool isUserCityIdForeignKeyMissingInCityTable = sqlException.Message.Contains("FK_User_City_CityId", StringComparison.Ordinal);

        return isConstraintViolation && isUserCityIdForeignKeyMissingInCityTable;
    }
}