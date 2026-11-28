using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;

namespace TravelApp.BusinessLogic.Auth;

/// <summary> Provides methods for validating account user names. </summary>
public static class UserNameValidator
{
    /// <summary>
    /// The minimum length of a user name.
    /// </summary>
    public const int MinLength = 4;
    /// <summary>
    /// The maximum length of a user name.
    /// </summary>
    public const int MaxLength = 30;

    /// <summary>Validates whether a user name is between 4 and 30 characters and contains only letters, digits, and underscore.</summary>
    /// <param name="userName">The user name to validate.</param>
    /// <exception cref="TravelAppValidationException">Thrown when the user name is missing, has the wrong length, or contains a character that is not allowed.</exception>
    public static void Validate(string? userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
        {
            throw new TravelAppValidationException("Brugernavnet skal udfyldes.");
        }

        if (userName.Length < MinLength)
        {
            throw new TravelAppValidationException($"Brugernavnet skal være mindst {MinLength} tegn.");
        }

        if (userName.Length > MaxLength)
        {
            throw new TravelAppValidationException($"Brugernavnet må højst være {MaxLength} tegn.");
        }

        foreach (char character in userName)
        {
            if (CharIsAsciiLetter(character) || CharIsOutsideAscii(character) || CharIsDigit(character) || CharIsUnderscore(character))
            {
                continue;
            }

            throw new TravelAppValidationException("Brugernavnet må kun indeholde bogstaver, tal og underscore.");
        }
    }

    /// <summary> Checks ASCII letters: A–Z and a–z. </summary>
    private static bool CharIsAsciiLetter(char character)
    {
        return char.IsAsciiLetter(character);
    }

    /// <summary> Checks characters outside ASCII, such as Æ, Ø and Å. </summary>
    private static bool CharIsOutsideAscii(char character)
    {
        bool characterIsLetter = char.IsLetter(character);
        bool characterIsNotAscii = char.IsAscii(character) is false;

        return characterIsLetter && characterIsNotAscii;
    }

    /// <summary> Checks numbers: 0–9. </summary>
    private static bool CharIsDigit(char character)
    {
        return char.IsAsciiDigit(character);
    }

    /// <summary> Checks underscore. </summary>
    private static bool CharIsUnderscore(char character)
    {
        return character == '_';
    }
}
