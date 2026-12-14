
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Handlers.ExternalLocations.GetExternalCityAndCountry;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Users.SetHomeCity
{
    /// <summary>Updates a user's home city from countries.dev.</summary>
    public class SetHomeCityHandler
    {
        private readonly IUserRepository _users;
        private readonly ICurrentUser _currentUser;
        private readonly GetExternalCityAndCountryHandler _getCityAndCountryHandler;

        public SetHomeCityHandler(IUserRepository users, ICurrentUser currentUser, GetExternalCityAndCountryHandler getCityAndCountryHandler)
        {
            _users = users;
            _currentUser = currentUser;
            _getCityAndCountryHandler = getCityAndCountryHandler;
        }

        public async Task SetHomeCityAsync(int userId, int externalCityId)
        {
            AccessRules.RequireCurrentUserIsOwnerOrAdmin(_currentUser, userId);

            ImportedCityDTO destination = await _getCityAndCountryHandler.GetExternalCityAndCountryFromId(externalCityId);

            await _users.SetHomeCityAsync(userId, destination);
        }
    }
}
