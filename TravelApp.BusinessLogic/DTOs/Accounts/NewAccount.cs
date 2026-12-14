using TravelApp.BusinessLogic.DTOs.Locations;

namespace TravelApp.BusinessLogic.DTOs.Accounts;

public record NewAccount(string FirstName, string LastName, DateOnly Birthday, DateTime CreatedAt, ImportedCityDTO HomeCity, string UserName, string NormalizedUserName, string PasswordHash);