
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.BusinessLogic.Handlers.Users.SetHomeCity
{
    /// <summary>Updates a user's home city from countries.dev.</summary>
    public class SetHomeCityHandler
    {
        private readonly ILocationsRepository _locations;
        private readonly IUserRepository _users;
        private readonly ICurrentUser _currentUser;
        private readonly ExternalCityResolver _externalCityResolver;

        public SetHomeCityHandler(ILocationsRepository locations, IUserRepository users, ICurrentUser currentUser, ExternalCityResolver externalCityResolver)
        {
            _locations = locations;
            _users = users;
            _currentUser = currentUser;
            _externalCityResolver = externalCityResolver;
        }

        public async Task SetHomeCityAsync(int userId, int externalCityId)
        {
            AccessRules.RequireCurrentUserIsOwnerOrAdmin(_currentUser, userId);

            ImportedCityDTO destination = await _externalCityResolver.ResolveAsync(externalCityId);

            City city = await _locations.FindOrCreateCityAsync(destination);

            await _users.SetHomeCityAsync(userId, city);
        }
    }
}
