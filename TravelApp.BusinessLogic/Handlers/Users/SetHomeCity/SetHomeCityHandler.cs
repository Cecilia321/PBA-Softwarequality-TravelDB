
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Users.SetHomeCity
{
    /// <summary>Updates a user's home city from countries.dev.</summary>
    public class SetHomeCityHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUser _currentUser;
        private readonly ExternalCityResolver _externalCityResolver;

        public SetHomeCityHandler(IUnitOfWork unitOfWork, ICurrentUser currentUser, ExternalCityResolver externalCityResolver)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _externalCityResolver = externalCityResolver;
        }

        public async Task SetHomeCityAsync(int userId, int externalCityId)
        {
            AccessRules.RequireCurrentUserIsOwnerOrAdmin(_currentUser, userId);

            ImportedCityDTO destination = await _externalCityResolver.ResolveAsync(externalCityId);

            await _unitOfWork.Users.SetHomeCityAsync(userId, destination);
            await _unitOfWork.CommitAsync();
        }
    }
}
