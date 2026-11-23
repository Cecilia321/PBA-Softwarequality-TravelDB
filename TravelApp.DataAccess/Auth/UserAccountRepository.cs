using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TravelApp.BusinessLogic.DTOs.Accounts;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.Models;

namespace TravelApp.DataAccess.Auth;

public sealed class UserAccountRepository(TravelDbContext db) : IUserAccountRepository
{
    public Task<LoginAccount?> FindAsync(string normalizedUserName)
    {
        return db.UserAccounts.AsNoTracking().Where(account => account.NormalizedUserName == normalizedUserName)
            .Select(account => new LoginAccount(account.TravelUserId, account.UserName, account.PasswordHash)).SingleOrDefaultAsync();
    }

    public async Task<int> CreateAsync(NewAccount account)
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

        return profile.Id;
    }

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

    private static bool IsMissingCity(DbUpdateException exception)
    {
        if (exception.InnerException is not SqlException sqlException)
        {
            return false;
        }

        bool isConstraintViolation = sqlException.Number == 547;
        bool concernsProfileCity = sqlException.Message.Contains("FK_User_City_CityId", StringComparison.Ordinal);

        return isConstraintViolation && concernsProfileCity;
    }
}