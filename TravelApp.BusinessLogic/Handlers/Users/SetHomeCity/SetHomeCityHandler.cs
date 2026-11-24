
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.UnitOfWork_Interfaces;
using TravelApp.BusinessLogic.Models;

namespace TravelApp.BusinessLogic.Handlers.Users.SetHomeCity
{
    /// <summary>Updates a user's home city from countries.dev.</summary>
    public class SetHomeCityHandler
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly ICurrentUser _currentUser;
        private readonly ExternalCityResolver _externalCityResolver;

        public SetHomeCityHandler(IUnitOfWorkFactory unitOfWorkFactory, ICurrentUser currentUser, ExternalCityResolver externalCityResolver)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _currentUser = currentUser;
            _externalCityResolver = externalCityResolver;
        }

        public async Task SetHomeCityAsync(int userId, int externalCityId)
        {
            await using IUnitOfWork unitOfWork = _unitOfWorkFactory.Create();
            AccessRules.RequireCurrentUserIsOwnerOrAdmin(_currentUser, userId);

            ImportedCityDTO destination = await _externalCityResolver.ResolveAsync(externalCityId);


            City city =
                await unitOfWork.Locations.FindOrCreateCityAsync(destination);

            await unitOfWork.Users.SetHomeCityAsync(userId, city);

            await unitOfWork.CommitAsync();
        }
    }
}
