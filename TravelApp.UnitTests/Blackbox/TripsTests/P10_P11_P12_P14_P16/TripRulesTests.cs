using FluentAssertions;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Trips;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.UnitTests.Blackbox.TripsTests.P10_P11_P12_P14_P16;

// P10, P11, P12, P14 and P16.
// Black-box Testing - Equivalence Partitioning and Boundary Value Analysis.
// Classical Approach.
// Parameterised Tests.
// No dependencies or test doubles.

/// <summary>
/// P10
/// P11
/// P12
/// P14-T01
/// P14-T02
/// P14-T03
/// P14-T04
/// P14-T05
/// P16-T01
/// P16-T02
/// P16-T03
/// P16-T04
/// P16-T05
/// </summary>
public class TripRulesTests
{
    #region P10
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
    #endregion


    #region P11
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
    #endregion

    #region P12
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
    #endregion


    #region P14
    // Test case: P14
    // Test level: Unit Test
    // Why: Varigheden er en ren regel uden afhængigheder. Derfor bruger vi Classical tilgang og ingen Mock eller Stub.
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
    #endregion

    #region P16
    // Test case: P16-T01, P16-T02, P16-T03
    // Test level: Unit Test
    // Why: Oprettelse beholder den givne status i TripRules. Reglen har ingen afhængigheder, så Classical tilgang passer.
    [Theory]
    [InlineData(TripStatus.Planned)]
    [InlineData(TripStatus.Started)]
    [InlineData(TripStatus.Completed)]
    public void StatusForCreate_WhenStatusIsKnown_ShouldKeepThatStatus(TripStatus status)
    {
        // Arrange

        // Act
        TripStatus createdStatus = TripRules.StatusForCreate(status);

        // Assert
        createdStatus.Should().Be(status);
    }

    // Test case: P16-T01, P16-T02, P16-T03
    // Test level: Unit Test
    // Why: Opdatering accepterer de samme tre statusser i VerifyStatus. Det er den samme isolerede regel, så Classical tilgang passer.
    [Theory]
    [InlineData(TripStatus.Planned)]
    [InlineData(TripStatus.Started)]
    [InlineData(TripStatus.Completed)]
    public void VerifyStatus_WhenStatusIsKnown_ShouldAcceptStatus(TripStatus status)
    {
        // Arrange

        // Act
        Action updateStatus = () => TripRules.VerifyStatus(status);

        // Assert
        updateStatus.Should().NotThrow();
    }

    // Test case: P16-T04
    // Test level: Unit Test
    // Why: Manglende status ved oprettelse bliver planlagt i StatusForCreate. Reglen har ingen afhængigheder, så en Unit Test er nok.
    [Fact]
    public void StatusForCreate_WhenStatusIsMissing_ShouldMarkTripAsPlanned()
    {
        // Arrange
        TripStatus? status = null;

        // Act
        TripStatus actualStatus = TripRules.StatusForCreate(status);

        // Assert
        actualStatus.Should().Be(TripStatus.Planned);
    }

    // Test case: P16-T05
    // Test level: Unit Test
    // Why: En ukendt status afvises af VerifyStatus. Det er en isoleret regel, så Classical tilgang passer.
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
    #endregion

}