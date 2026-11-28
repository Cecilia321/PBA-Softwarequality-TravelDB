namespace TravelApp.BusinessLogic.DTOs.Accounts;

/// <summary>Contains the identity of the currently authenticated user.</summary>
public sealed class CurrentUserResponse
{
    /// <summary>Gets the user identifier.</summary>
    public int UserId { get; init; }

    /// <summary>Gets the user name.</summary>
    public string UserName { get; init; } = string.Empty;

    /// <summary>Gets whether the user is an administrator.</summary>
    public bool IsAdmin { get; init; }
}