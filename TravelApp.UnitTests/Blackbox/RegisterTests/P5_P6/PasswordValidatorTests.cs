using FluentAssertions;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;

namespace TravelApp.UnitTests.Blackbox.RegisterTests.P5_P6;

// P5 - Password length.
// P6 - Allowed password characters.
// Black-box Testing - Equivalence Partitioning and Boundary Value Analysis.
// Classical Approach.
// Partitioned Parameterised Tests.
// No dependencies or test doubles.

/// <summary>
/// P5
/// P6-T01
/// P6-T02
/// P6-T03
/// P6-T04
/// P6-T05
/// P6-T06
/// P6-T07
/// P6-T08
/// P6-T09
/// P6-T10
/// P6-T11
/// P6-T12
/// P6-T13
/// P6-T14
/// P6-T15
/// </summary>
public class PasswordValidatorTests
{
    // P5 - Valid password lengths
    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(17)]
    [InlineData(29)]
    [InlineData(30)]
    public void Validate_WhenPasswordLengthIsValid_ShouldAcceptPassword(
        int length)
    {
        // Arrange
        string password = new string('a', length);

        // Act
        Action act = () => PasswordValidator.Validate(password);

        // Assert
        act.Should().NotThrow();
    }


    // P5 - Whitespace-only passwords with valid lengths
    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(17)]
    [InlineData(29)]
    [InlineData(30)]
    public void Validate_WhenPasswordContainsOnlyWhitespace_ShouldAcceptPassword(
        int length)
    {
        // Arrange
        string password = new string(' ', length);

        // Act
        Action act = () => PasswordValidator.Validate(password);

        // Assert
        act.Should().NotThrow();
    }


    // P5 - negative test: Invalid password lengths
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(31)]
    [InlineData(32)]
    [InlineData(50)]
    public void Validate_WhenPasswordLengthIsInvalid_ShouldRejectPassword(
        int length)
    {
        // Arrange
        string password = new string('a', length);

        // Act
        Action act = () => PasswordValidator.Validate(password);

        // Assert
        act.Should().Throw<TravelAppValidationException>();
    }


    // P5 - Edge case: missing password
    [Fact]
    public void Validate_WhenPasswordIsNull_ShouldRejectPassword()
    {
        // Arrange
        string? password = null;

        // Act
        Action act = () => PasswordValidator.Validate(password);

        // Assert
        act.Should().Throw<TravelAppValidationException>();
    }


    // P6 - positive test: All character types are allowed
    [Theory]
    [InlineData("abcdef")]     // P6-T01
    [InlineData("ABCDEF")]     // P6-T02
    [InlineData("ÆØÅæøå")]     // P6-T03
    [InlineData("123456")]     // P6-T04
    [InlineData("!!!!")]       // P6-T05
    [InlineData("@@@@")]       // P6-T06
    [InlineData("####")]       // P6-T07
    [InlineData("$$$$")]       // P6-T08
    [InlineData("%%%%")]       // P6-T09
    [InlineData("&&&&")]       // P6-T10
    [InlineData("____")]       // P6-T11
    [InlineData("----")]       // P6-T12
    [InlineData("🌍🌍🌍🌍")]  // P6-T13
    [InlineData("Travel App")] // P6-T14
    [InlineData("Abc123!")]    // P6-T15
    public void Validate_WhenPasswordContainsValidCharacters_ShouldAcceptPassword(
    string password)
    {
        // Arrange - Test data provided by InlineData

        // Act
        Action act = () => PasswordValidator.Validate(password);

        // Assert
        act.Should().NotThrow();
    }
}