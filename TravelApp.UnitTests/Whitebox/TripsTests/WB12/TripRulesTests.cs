using FluentAssertions;
using TravelApp.BusinessLogic.Handlers.Trips;

namespace TravelApp.UnitTests.Whitebox.TripsTests.WB12;

/// <summary>
/// WB12-S1: Trip duration when the start date is missing.
/// WB12-S2: Trip duration when the end date is missing.
/// </summary>
public class TripRulesTests
{
    public static TheoryData<DateTime?, DateTime?> MissingDateCases
    {
        get
        {
            DateTime startDate = new DateTime(2026, 6, 10, 0, 0, 0, DateTimeKind.Unspecified);
            DateTime endDate = new DateTime(2026, 6, 13, 0, 0, 0, DateTimeKind.Unspecified);

            DateTime? missingStartDate = null;
            DateTime? missingEndDate = null;

            TheoryData<DateTime?, DateTime?> testCases = new();

            // WB12-S1: Missing start date
            testCases.Add(missingStartDate, endDate);

            // WB12-S2: Missing end date
            testCases.Add(startDate, missingEndDate);

            return testCases;
        }
    }

    // Test case: ......... WB12-S1, WB12-S2
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Ingen
    // Test Design: ....... Condition Testing, Parameterized Testing
    // Why: ............... Rejsens varighed skal være nul dage, hvis enten startdatoen eller slutdatoen mangler.
    [Theory]
    [MemberData(nameof(MissingDateCases))]
    public void CountInclusiveDurationDays_WhenOneDateIsMissing_ShouldReturnZero(DateTime? startDate, DateTime? endDate)
    {
        // Arrange
        int expectedDurationDays = 0;

        // Act
        int actualDurationDays = TripRules.CountInclusiveDurationDays(startDate, endDate);

        // Assert
        actualDurationDays.Should().Be(expectedDurationDays);
    }
}