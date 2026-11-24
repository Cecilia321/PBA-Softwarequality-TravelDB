using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Users;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Users.GetUserProfile
{
    /// <summary>Handles the get user profile use case.</summary>
    public class GetUserProfileHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new GetUserProfileHandler instance.</summary>
        /// <param name="unitOfWork">The unit of work factory.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        public GetUserProfileHandler(IUnitOfWork unitOfWork, ICurrentUser currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        /// <summary>Retrieves user profile.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>The user profile.</returns>
        /// <exception cref="TravelAppNotFoundException">Thrown when the user does not exist.</exception>
        /// <exception cref="TravelAppForbiddenException">Thrown when the profile is private and the current user is neither the owner nor an administrator.</exception>
        public async Task<UserProfileResponse> GetUserProfileAsync(int userId)
        {
            if (userId != _currentUser.UserId)
            {
                throw new TravelAppForbiddenException(
                    "You cannot view another user's profile.");
            }

            UserProfileDTO? existingProfile = await _unitOfWork.Users.GetProfileAsync(userId);

            if (existingProfile is null)
            {
                throw new TravelAppNotFoundException(
                    $"User with ID {userId} was not found.");
            }

            return new UserProfileResponse
            {
                UserId = existingProfile.UserId,
                FullName = existingProfile.FullName,
                Age = existingProfile.Age,
                HomeCity = existingProfile.HomeCity,
                HomeCountry = existingProfile.HomeCountry,
                MemberSince = existingProfile.MemberSince,
                ReviewedTrips = existingProfile.ReviewedTrips
            };
        }
    }
}
