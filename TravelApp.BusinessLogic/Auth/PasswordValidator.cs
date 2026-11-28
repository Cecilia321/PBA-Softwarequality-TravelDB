namespace TravelApp.BusinessLogic.Auth;

/// <summary> Provides methods for validating account passwords. </summary>
public static class PasswordValidator
{
    public const int MinLength = 6;
    public const int MaxLength = 30;

    /// <summary> Validates whether a password meets the defined criteria. </summary>
    public static bool IsValid(string? password)
    {
        return password is { Length: >= MinLength and <= MaxLength } && !string.IsNullOrWhiteSpace(password);
    }
}