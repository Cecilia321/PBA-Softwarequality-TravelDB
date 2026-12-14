using FluentAssertions;
using Moq;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Users.GetTravelHistory;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.UnitTests.Whitebox.UsersTests.WB07;

/// <summary>
/// WB07-S1: Travel history requested for a non-existing user.
/// </summary>
public class GetTravelHistoryHandlerTests
{
    private readonly Mock<IUserRepository> _usersStub;
    private readonly Mock<ICurrentUser> _currentUserStub;
    private readonly GetTravelHistoryHandler _handler;

    public GetTravelHistoryHandlerTests()
    {
        _usersStub = new Mock<IUserRepository>();
        _currentUserStub = new Mock<ICurrentUser>();

        _handler = new GetTravelHistoryHandler(_usersStub.Object, _currentUserStub.Object);
    }

    // Test case: ......... WB07-S1
    // Test level: ........ Unit Test
    // Layer: ............. BusinessLogic
    // Testing Approach: .. Classical
    // Verification: ...... Output-based
    // Test Doubles: ...... Stub, Dummy
    // Why: ............... Rejsehistorik for en ikke-eksisterende bruger skal afvises med en specifik exception frem for at returnere en tom rejsehistorik.
    [Fact]
    public async Task GetTravelHistoryAsync_WhenUserDoesNotExist_ShouldThrowTravelAppNotFoundException()
    {
        // Arrange
        int nonExistingUserId = 42;

        _usersStub.Setup(repository => repository.UserExistsAsync(nonExistingUserId)).ReturnsAsync(false);

        // Act
        Func<Task> act = () => _handler.GetTravelHistoryAsync(nonExistingUserId);

        // Assert
        await act.Should().ThrowExactlyAsync<TravelAppNotFoundException>();
    }
}