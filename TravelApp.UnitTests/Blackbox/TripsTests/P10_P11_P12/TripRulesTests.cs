using FluentAssertions;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Trips;

namespace TravelApp.UnitTests.Blackbox.TripsTests;

// P10 - FR-13: A trip must contain between 0 and 100 destinations.
// Classical approach:
// Real business logic is used.
// No mocks are needed because TripRules has no dependencies.

// P11 - FR-17: The start date must be today or later.

// P12 - FR-18: The end date must be at least one day after the start date.

public class TripRulesTests
{
    // P10 - positive tests
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(50)]
    [InlineData(99)]
    [InlineData(100)]
    public void VerifyCount_WhenDestinationCountIsValid_ShouldAcceptCount(int destinationCount)
    {
        // Arrange - Test data provided by InlineData

        // Act
        Action act = () => TripRules.VerifyCount(destinationCount);
       
        // Assert
        act.Should().NotThrow();
    }

    // P10 - negative tests
    [Theory]
    [InlineData(101)]
    [InlineData(102)]
    [InlineData(150)]
    public void VerifyCount_WhenDestinationCountIsInvalid_ShouldRejectCount(
        int destinationCount)
    {
        // Arrange - Test data provided by InlineData

        // Act
        Action act = () => TripRules.VerifyCount(destinationCount);
      
        // Assert
        act.Should().Throw<TravelAppValidationException>();
    }

    // P11 - positive tests
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(10)]
    public void VerifyStartDate_WhenStartDateIsValid_ShouldAcceptStartDate(int days)
    {
        // Arrange
        DateTime startDate = DateTime.UtcNow.Date.AddDays(days);

        // Act
        Action act = () => TripRules.VerifyStartDate(startDate);
        
        // Assert
        act.Should().NotThrow();
    }

    // P11 - negative tests
    [Theory]
    [InlineData(-10)]
    [InlineData(-2)]
    [InlineData(-1)]
    public void VerifyStartDate_WhenStartDateIsInvalid_ShouldRejectStartDate(
        int days)
    {
        // Arrange
        //volitile dependency: DateTime.UtcNow is volatile and can change between test runs, so we use a relative date.
        DateTime startDate = DateTime.UtcNow.Date.AddDays(days);

        // Act
        Action act = () => TripRules.VerifyStartDate(startDate);

        // Assert
        act.Should().Throw<TravelAppValidationException>();
    }


    // P11 - positive tests: Edge case: missing start date
    [Fact]
    public void VerifyStartDate_WhenStartDateIsNull_ShouldAcceptStartDate()
    {
        // Arrange
        DateTime? startDate = null;

        // Act
        Action act = () => TripRules.VerifyStartDate(startDate);

        // Assert
        act.Should().NotThrow();
    }

    // P12 - positive tests
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(5)]
    public void VerifyEndDate_WhenEndDateIsValid_ShouldAcceptEndDate(int days)
    {
        // Arrange
        DateTime startDate = new DateTime(2026, 12, 10);
        DateTime endDate = startDate.AddDays(days);

        // Act
        Action act = () => TripRules.VerifyEndDate(startDate, endDate);

        // Assert
        act.Should().NotThrow();
    }

    // P12 - negative tests
    [Theory]
    [InlineData(-5)]
    [InlineData(-1)]
    [InlineData(0)]
    public void VerifyEndDate_WhenEndDateIsInvalid_ShouldRejectEndDate(int days)
    {
        // Arrange
        DateTime startDate = new DateTime(2026, 12, 10);
        DateTime endDate = startDate.AddDays(days);

        // Act
        Action act = () => TripRules.VerifyEndDate(startDate, endDate);

        // Assert
        act.Should().Throw<TravelAppValidationException>();
    }

    // P12 - positive edge case: missing end date
    [Fact]
    public void VerifyEndDate_WhenEndDateIsNull_ShouldAcceptEndDate()
    {
        // Arrange
        DateTime startDate = new DateTime(2026, 12, 10);
        DateTime? endDate = null;

        // Act
        Action act = () => TripRules.VerifyEndDate(startDate, endDate);

        // Assert
        act.Should().NotThrow();
    }

    // P12 - positive edge case: missing start date
    [Fact]
    public void VerifyEndDate_WhenStartDateIsNull_ShouldAcceptEndDate()
    {
        // Arrange
        DateTime? startDate = null;
        DateTime endDate = new DateTime(2026, 12, 15);

        // Act
        Action act = () => TripRules.VerifyEndDate(startDate, endDate);

        // Assert
        act.Should().NotThrow();
    }

    // P12 - positive edge case: both dates are missing
    [Fact]
    public void VerifyEndDate_WhenBothDatesAreNull_ShouldAcceptDates()
    {
        // Arrange
        DateTime? startDate = null;
        DateTime? endDate = null;

        // Act
        Action act = () => TripRules.VerifyEndDate(startDate, endDate);

        // Assert
        act.Should().NotThrow();
    }
}