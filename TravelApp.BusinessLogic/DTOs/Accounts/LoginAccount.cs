namespace TravelApp.BusinessLogic.DTOs.Accounts;

public record LoginAccount(int UserId, string UserName, string PasswordHash, bool IsAdmin);