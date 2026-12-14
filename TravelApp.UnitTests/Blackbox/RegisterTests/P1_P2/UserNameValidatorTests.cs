using FluentAssertions;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;

namespace TravelApp.UnitTests.Blackbox.RegisterTests.P1_P2;

// P1 - Username length.
// P2 - Allowed username characters.
// Black-box Testing - Equivalence Partitioning and Boundary Value Analysis.
// Classical Approach.
// Partitioned Parameterised Tests.
// No dependencies or test doubles.

/// <summary>
/// P1
/// P2-T01
/// P2-T02
/// P2-T03
/// P2-T04
/// P2-T05
/// P2-T06
/// P2-T07
/// P2-T08
/// P2-T09
/// P2-T10
/// P2-T11
/// P2-T12
/// P2-T13
/// P2-T14
/// P2-T15
/// P2-T16
/// </summary>
public class UserNameValidatorTests
{

    // P1 - Positive tests
    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(17)]
    [InlineData(29)]
    [InlineData(30)]
    public void Validate_WhenUserNameLengthIsValid_ShouldAcceptUserName(int length)
    {
        // Arrange
        string userName = new string('a', length);

        // Act
        Action act = () => UserNameValidator.Validate(userName);

        // Assert
        act.Should().NotThrow();
    }

    // P1 - Negative tests
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(31)]
    [InlineData(32)]
    [InlineData(50)]
    public void Validate_WhenUserNameLengthIsInvalid_ShouldRejectUserName(int length)
    {
        // Arrange
        string userName = new string('a', length);

        // Act
        Action act = () => UserNameValidator.Validate(userName);

        // Assert
        act.Should().Throw<TravelAppValidationException>();
    }

    // P1 - edgecase - negative test for Null
    [Fact]
    public void Validate_WhenUserNameIsNull_ShouldRejectUserName()
    {
        // Arrange
        string? userName = null;

        // Act
        Action act = () => UserNameValidator.Validate(userName);

        // Assert
        act.Should().Throw<TravelAppValidationException>();
    }

    // P2 - Positive tests - 
    [Theory]
    [InlineData("Travel")]      // P2-T01
    [InlineData("ÆØÅæøå")]      // P2-T02
    [InlineData("123456")]      // P2-T03
    [InlineData("____")]        // P2-T04
    [InlineData("Travel_123")]  // P2-T05
    public void Validate_WhenUserNameContainsAllowedCharacters_ShouldAcceptUserName(string userName)
    {
        // Arrange - InlineData

        // Act
        Action act = () => UserNameValidator.Validate(userName);

        // Assert
        act.Should().NotThrow();
    }

    // P2- Negative tests
    [Theory]
    [InlineData("!!!!")]        // P2-T06
    [InlineData("++++")]        // P2-T07
    [InlineData("££££")]        // P2-T08
    [InlineData("@@@@")]        // P2-T09
    [InlineData("[[[[")]        // P2-T10
    [InlineData("''''")]        // P2-T11
    [InlineData("🌍🌍🌍🌍")]   // P2-T12
    [InlineData("Travel\n")]    // P2-T13
    [InlineData("Travel!")]     // P2-T14
    [InlineData("Travel 123")]  // P2-T15
    [InlineData("Travel@123")]  // P2-T16
    public void Validate_WhenUserNameContainsInvalidCharacters_ShouldRejectUserName(string userName)
    {
        // Arrange - InlineData

        // Act
        Action act = () => UserNameValidator.Validate(userName);

        // Assert
        act.Should().Throw<TravelAppValidationException>();
    }
}