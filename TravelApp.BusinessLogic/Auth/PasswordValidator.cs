namespace TravelApp.BusinessLogic.Auth;

    public static class PasswordValidator
    {
    public const int MinLength = 6;
    public const int MaxLength = 30;

        public static bool IsValid(string? password)
        {
        return password is { Length: >= MinLength and <= MaxLength } && !string.IsNullOrWhiteSpace(password);
    }
}