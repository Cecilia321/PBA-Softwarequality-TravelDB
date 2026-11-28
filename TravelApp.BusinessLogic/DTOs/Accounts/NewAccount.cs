using TravelApp.BusinessLogic.DTOs.ExternalLocations;

namespace TravelApp.BusinessLogic.DTOs.Accounts;

public record NewAccount(string FirstName, string LastName, DateOnly Birthday, DateTime CreatedAt, ImportedCityDTO HomeCity, string UserName, string NormalizedUserName, string PasswordHash);