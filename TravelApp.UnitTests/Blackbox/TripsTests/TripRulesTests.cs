using FluentAssertions;
using TravelApp.BusinessLogic.Handlers.Trips;

namespace TravelApp.UnitTests.Blackbox.TripsTests;

/// <summary>Black-box tests for P14 (beregning af rejsevarighed, FR-08, FR-18).</summary>
public class TripRulesTests
{
    // P14-T01: 10 til 15 juni 2027 → 6 dage (samme måned).
    // P14-T02: 28 juni til 3 juli 2027 → 6 dage (månedsskifte).
    // P14-T03: 30 dec. 2027 til 2 jan. 2028 → 4 dage (årsskifte).
    // P14-T04: 28 feb. til 1 marts 2027 → 2 dage (normalår).
    // P14-T05: 28 feb. til 1 marts 2028 → 3 dage (skudår).
    [Theory]
    [InlineData(2027, 6, 10, 2027, 6, 15, 6)]
    [InlineData(2027, 6, 28, 2027, 7, 3, 6)]
    [InlineData(2027, 12, 30, 2028, 1, 2, 4)]
    [InlineData(2027, 2, 28, 2027, 3, 1, 2)]
    [InlineData(2028, 2, 28, 2028, 3, 1, 3)]
    public void CountInclusiveDurationDays_WhenStartAndEndDatesAreProvided_ShouldCountBothDays(
        int startYear,
        int startMonth,
        int startDay,
        int endYear,
        int endMonth,
        int endDay,
        int expectedDurationDays)
    {
        // Arrange
        DateTime startDate = new DateTime(startYear, startMonth, startDay);
        DateTime endDate = new DateTime(endYear, endMonth, endDay);

        // Act
        int actualDurationDays = TripRules.CountInclusiveDurationDays(startDate, endDate);

        // Assert
        actualDurationDays.Should().Be(expectedDurationDays);
    }
}
