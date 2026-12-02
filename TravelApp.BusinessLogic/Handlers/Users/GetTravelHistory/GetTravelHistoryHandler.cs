using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Users;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Trips;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Users.GetTravelHistory;

/// <summary>Returns destination visits from a user's completed trips.</summary>
public class GetTravelHistoryHandler
{
    private readonly IUserRepository _users;
    private readonly ICurrentUser _currentUser;

    /// <summary>Initializes a new instance of the <see cref="GetTravelHistoryHandler"/> class.</summary>
    /// <param name="users">The users repository.</param>
    /// <param name="currentUser">The current logged-in user.</param>
    public GetTravelHistoryHandler(IUserRepository users, ICurrentUser currentUser)
    {
        _users = users;
        _currentUser = currentUser;
    }

    /// <summary>Returns the user's travel history from completed trips, one row per destination visit.</summary>
    /// <param name="userId">The user identifier.</param>
    /// <returns>The completed visits, newest end date first.</returns>
    /// <exception cref="TravelAppNotFoundException">Thrown when the user does not exist.</exception>
    /// <exception cref="TravelAppForbiddenException">Thrown when the current user cannot view the history.</exception>
    public async Task<List<GetTravelHistoryResponse>> GetTravelHistoryAsync(int userId)
    {
        bool userExists = await _users.UserExistsAsync(userId);

        if (userExists is false)
        {
            throw new TravelAppNotFoundException($"Bruger med id {userId} blev ikke fundet.");
        }

        AccessRules.RequireCurrentUserIsOwnerOrAdmin(_currentUser, userId);

        List<TravelHistoryDTO> visits = await _users.GetTravelHistoryAsync(userId);

        List<GetTravelHistoryResponse> history = visits.Select(visit => new GetTravelHistoryResponse
        {
            City = visit.City,
            Country = visit.Country,
            TripId = visit.TripId,
            StartDate = visit.StartDate,
            EndDate = visit.EndDate,
            DurationDays = TripRules.CountInclusiveDurationDays(visit.StartDate, visit.EndDate)
        }).ToList();

        return history;
    }
}
