using FluentAssertions;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Trips;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.UnitTests.Blackbox.TripsTests;

/// <summary>Black-box tests for P14 (beregning af rejsevarighed, FR-08, FR-18) and P16 (gyldige rejsestatusser, FR-14).</summary>
public class TripRulesTests
{
    // Inlcusive start and end dates, e.g. 10th to 15th is 6 days, not 5.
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

    [Fact]
    public void VerifyStartDate_WhenStartDateIsToday_ShouldAcceptDate()
    {
        // Arrange
        int todayYear = 2026;
        int todayMonth = 12;
        int todayDay = 3;
        DateOnly today = new DateOnly(todayYear, todayMonth, todayDay);

        int startYear = 2026;
        int startMonth = 12;
        int startDay = 3;
        DateTime startDate = new DateTime(startYear, startMonth, startDay);

        // Act
        Action act = () => TripRules.VerifyStartDate(startDate, today);

        // Assert
        act.Should().NotThrow();
    }

    [Fact]
    public void VerifyStartDate_WhenStartDateIsBeforeToday_ShouldRejectDate()
    {
        // Arrange
        int todayYear = 2026;
        int todayMonth = 12;
        int todayDay = 3;
        DateOnly today = new DateOnly(todayYear, todayMonth, todayDay);

        int startYear = 2026;
        int startMonth = 12;
        int startDay = 2;
        DateTime startDate = new DateTime(startYear, startMonth, startDay);

        // Act
        Action act = () => TripRules.VerifyStartDate(startDate, today);

        // Assert
        act.Should().Throw<TravelAppValidationException>();
    }
}
