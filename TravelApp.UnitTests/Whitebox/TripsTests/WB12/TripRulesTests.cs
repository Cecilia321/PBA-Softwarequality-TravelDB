using FluentAssertions;
using TravelApp.BusinessLogic.Handlers.Trips;

namespace TravelApp.UnitTests.Whitebox.TripsTests.WB12;

public class TripRulesTests
{
    // Test case: WB12-S1
    // Test level: Unit Test
    // Why: En rejse med kun en slutdato skal have en varighed på 0 dage.
    [Fact]
    public void CountInclusiveDurationDays_WhenStartDateIsMissing_ShouldReturnZero()
    {
        // Arrange
        DateTime? startDate = null;
        DateTime endDate = new DateTime(2026, 6, 13, 0, 0, 0, DateTimeKind.Unspecified);
        int expectedDurationDays = 0;

        // Act
        int actualDurationDays = TripRules.CountInclusiveDurationDays(startDate, endDate);

        // Assert
        actualDurationDays.Should().Be(expectedDurationDays);
    }

    // Test case: WB12-S2
    // Test level: Unit Test
    // Why: En rejse med kun en startdato skal have en varighed på 0 dage.
    [Fact]
    public void CountInclusiveDurationDays_WhenEndDateIsMissing_ShouldReturnZero()
    {
        // Arrange
        DateTime startDate = new DateTime(2026, 6, 10, 0, 0, 0, DateTimeKind.Unspecified);
        DateTime? endDate = null;
        int expectedDurationDays = 0;

        // Act
        int actualDurationDays = TripRules.CountInclusiveDurationDays(startDate, endDate);

        // Assert
        actualDurationDays.Should().Be(expectedDurationDays);
    }

    // Test case: WB12-S3
    // Test level: Unit Test
    // Why: En rejse uden datoer skal have en varighed på 0 dage.
    [Fact]
    public void CountInclusiveDurationDays_WhenBothDatesAreMissing_ShouldReturnZero()
    {
        // Arrange
        DateTime? startDate = null;
        DateTime? endDate = null;
        int expectedDurationDays = 0;

        // Act
        int actualDurationDays = TripRules.CountInclusiveDurationDays(startDate, endDate);

        // Assert
        actualDurationDays.Should().Be(expectedDurationDays);
    }
}