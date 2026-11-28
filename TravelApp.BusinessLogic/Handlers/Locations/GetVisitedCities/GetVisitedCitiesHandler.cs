using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Locations.GetVisitedCities;

/// <summary>Retrieves unique cities visited on completed trips.</summary>
public class GetVisitedCitiesHandler
{
    private readonly IUserRepository _users;
    private readonly ICurrentUser _currentUser;

    /// <summary>Initializes a new instance of the <see cref="GetVisitedCitiesHandler"/> class.</summary>
    /// <param name="users">The users repository.</param>
    /// <param name="currentUser">The current logged-in user.</param>
    public GetVisitedCitiesHandler(IUserRepository users, ICurrentUser currentUser)
    {
        _users = users;
        _currentUser = currentUser;
    }

    /// <summary>Retrieves the user's unique visited cities.</summary>
    /// <param name="userId">The user identifier.</param>
    /// <returns>The cities visited on completed trips.</returns>
    /// <exception cref="TravelAppNotFoundException">Thrown when the user does not exist.</exception>
    /// <exception cref="TravelAppForbiddenException">Thrown when the current user cannot view the cities.</exception>
    public async Task<List<GetVisitedCitiesResponse>> GetVisitedCitiesAsync(int userId)
    {
        bool userExists = await _users.UserExistsAsync(userId);

        if (userExists is false)
        {
            throw new TravelAppNotFoundException($"Bruger med id {userId} blev ikke fundet.");
        }

        AccessRules.RequireCurrentUserIsOwnerOrAdmin(_currentUser, userId);

        List<VisitedCityDTO> cities = await _users.GetVisitedCitiesAsync(userId);

        return cities.Select(city => new GetVisitedCitiesResponse
        {
            Id = city.Id,
            Name = city.Name,
            Country = city.Country
        }).ToList();
    }
}
