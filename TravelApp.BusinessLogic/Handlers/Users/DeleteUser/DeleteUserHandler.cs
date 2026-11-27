using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Auth;

namespace TravelApp.BusinessLogic.Handlers.Users.DeleteUser
{
    /// <summary>Handles the delete user use case.</summary>
    public class DeleteUserHandler
    {
        private readonly IUserRepository _users;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new DeleteUserHandler instance.</summary>
        /// <param name="users">The users repository.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        public DeleteUserHandler(IUserRepository users, ICurrentUser currentUser)
        {
            _users = users;
            _currentUser = currentUser;
        }

        /// <summary>Deletes the user with the specified identifier.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <exception cref="TravelAppForbiddenException">Thrown when the current user cannot delete the user.</exception>
        /// <exception cref="TravelAppNotFoundException">Thrown when the user does not exist.</exception>
        public async Task DeleteUserAsync(int userId)
        {
            AccessRules.RequireCurrentUserIsOwnerOrAdmin(_currentUser, userId);

            await _users.DeleteAsync(userId);
        }
    }
}
