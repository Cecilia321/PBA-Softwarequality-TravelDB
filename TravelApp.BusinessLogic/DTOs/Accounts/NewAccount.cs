namespace TravelApp.BusinessLogic.DTOs.Accounts;

public record NewAccount(string FirstName, string LastName, DateOnly Birthday, DateTime CreatedAt, int CityId, string UserName, string NormalizedUserName, string PasswordHash);