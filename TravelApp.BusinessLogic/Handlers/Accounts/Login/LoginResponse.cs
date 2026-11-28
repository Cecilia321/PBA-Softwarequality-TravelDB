namespace TravelApp.BusinessLogic.Handlers.Accounts.Login;

public class LoginResponse
{
    public int UserId { get; init; }
    public string UserName { get; init; } = string.Empty;
    public bool IsAdmin { get; init; }
}