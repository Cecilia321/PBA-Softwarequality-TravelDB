using FluentAssertions;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Trips;
using TravelApp.BusinessLogic.Models;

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
        DateOnly today = new DateOnly(2026, 12, 10);
        DateTime startDate = new DateTime(2026, 12, 10).AddDays(days);

        // Act
        Action act = () => TripRules.VerifyStartDate(startDate, today);

        // Assert
        act.Should().NotThrow();
    }

    // P11 - negative tests
    [Theory]
    [InlineData(-10)]
    [InlineData(-2)]
    [InlineData(-1)]
    public void VerifyStartDate_WhenStartDateIsInvalid_ShouldRejectStartDate(int days)
    {
        // Arrange
        DateOnly today = new DateOnly(2026, 12, 10);
        DateTime startDate = new DateTime(2026, 12, 10).AddDays(days);

        // Act
        Action act = () => TripRules.VerifyStartDate(startDate, today);

        // Assert
        act.Should().Throw<TravelAppValidationException>();
    }

    // P11 - positive edge case: missing start date
    [Fact]
    public void VerifyStartDate_WhenStartDateIsNull_ShouldAcceptStartDate()
    {
        // Arrange
        DateOnly today = new DateOnly(2026, 12, 10);
        DateTime? startDate = null;

        // Act
        Action act = () => TripRules.VerifyStartDate(startDate, today);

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


    // Inlcusive start and end dates, e.g. 10th to 15th is 6 days, not 5.
    // P14
    [Theory]
    [InlineData(2027, 6, 10, 2027, 6, 15, 6)]   // P14-T01: 2027-06-10 to 2027-06-15, is 6 days
    [InlineData(2027, 6, 28, 2027, 7, 3, 6)]    // P14-T02: 2027-06-28 to 2027-07-03, is 6 days
    [InlineData(2027, 12, 30, 2028, 1, 2, 4)]   // P14-T03: 2027-12-30 to 2028-01-02, is 4 days
    [InlineData(2027, 2, 28, 2027, 3, 1, 2)]    // P14-T04: 2027-02-28 to 2027-03-01, is 2 days
    [InlineData(2028, 2, 28, 2028, 3, 1, 3)]    // P14-T05: 2028-02-28 to 2028-03-01, is 3 days (leap year)
    public void CountInclusiveDurationDays_WhenStartAndEndDatesAreProvided_ShouldCountBothDays(int startYear, int startMonth, int startDay, int endYear, int endMonth, int endDay, int expectedDurationDays)
    {
        // Arrange
        DateTime startDate = new DateTime(startYear, startMonth, startDay);
        DateTime endDate = new DateTime(endYear, endMonth, endDay);

        // Act
        int actualDurationDays = TripRules.CountInclusiveDurationDays(startDate, endDate);

        // Assert
        actualDurationDays.Should().Be(expectedDurationDays);
    }

    // P16-T01, P16-T02, P16-T03: planlagt, startet og afsluttet.
    [Theory]
    [InlineData(TripStatus.Planned)]
    [InlineData(TripStatus.Started)]
    [InlineData(TripStatus.Completed)]
    public void VerifyStatus_WhenStatusIsKnown_ShouldAcceptStatus(TripStatus status)
    {
        // Act
        Action act = () => TripRules.VerifyStatus(status);

        // Assert
        act.Should().NotThrow();
    }

    // P16-T05: ukendt status afvises.
    [Fact]
    public void VerifyStatus_WhenStatusIsUnknown_ShouldRejectStatus()
    {
        // Arrange
        TripStatus unknownStatus = (TripStatus)99;

        // Act
        Action act = () => TripRules.VerifyStatus(unknownStatus);

        // Assert
        act.Should().Throw<TravelAppValidationException>();
    }


}