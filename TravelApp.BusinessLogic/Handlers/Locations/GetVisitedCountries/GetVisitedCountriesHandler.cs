using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Locations.GetVisitedCountries
{
    /// <summary>Retrieves countries visited on completed trips for a user's travel map.</summary>
    public class GetVisitedCountriesHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new GetVisitedCountriesHandler instance.</summary>
        /// <param name="unitOfWork">The unit of work factory.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        public GetVisitedCountriesHandler(IUnitOfWork unitOfWork, ICurrentUser currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        /// <summary>Retrieves visited countries.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>The countries visited on completed trips.</returns>
        /// <exception cref="TravelAppNotFoundException">Thrown when the user does not exist.</exception>
        /// <exception cref="TravelAppForbiddenException">Thrown when the profile is private and the current user is neither the owner nor an administrator.</exception>
        public async Task<List<GetVisitedCountriesResponse>> GetVisitedCountriesAsync(int userId)
        {

            bool userExists = await _unitOfWork.Users.UserExistsAsync(userId);

            if (!userExists)
            {
                throw new TravelAppNotFoundException($"User with ID {userId} was not found.");
            }

            AccessRules.RequireCurrentUserIsOwnerOrAdmin(_currentUser, userId);

            List<VisitedCountryDTO> countriesFromDb = await _unitOfWork.Users.GetVisitedCountriesAsync(userId);

            List<GetVisitedCountriesResponse> visitedCountriesResponse = countriesFromDb.Select(country => new GetVisitedCountriesResponse
            {
                Id = country.Id,
                ContinentId = country.ContinentId,
                Name = country.Name
            }).ToList();

            return visitedCountriesResponse;
        }
    }
}
