using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;

namespace TravelApp.BusinessLogic.Auth;

/// <summary> Provides methods for validating account passwords. </summary>
public static class PasswordValidator
{
    /// <summary>
    /// The minimum length of a password.
    /// </summary>
    public const int MinLength = 4;
    /// <summary>
    /// The maximum length of a password.
    /// </summary>
    public const int MaxLength = 30;

    /// <summary>Validates whether a password is between 4 and 30 characters. Every character is allowed.</summary>
    /// <param name="password">The password to validate.</param>
    /// <exception cref="TravelAppValidationException">Thrown when the password is missing or has the wrong length.</exception>
    public static void Validate(string? password)
    {
        // Skift til string.IsNullOrWhiteSpace(password) hvis,
        // det skal være tilladt at bruge mellemrum i adgangskoden. fx. en sådan adgangskode: "    "
        if (string.IsNullOrEmpty(password))
        {
            throw new TravelAppValidationException("Adgangskoden skal udfyldes.");
        }

        if (password.Length < MinLength)
        {
            throw new TravelAppValidationException($"Adgangskoden skal være mindst {MinLength} tegn.");
        }

        if (password.Length > MaxLength)
        {
            throw new TravelAppValidationException($"Adgangskoden må højst være {MaxLength} tegn.");
        }
    }
}
