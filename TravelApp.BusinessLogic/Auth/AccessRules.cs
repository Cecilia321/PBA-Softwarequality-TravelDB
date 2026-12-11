
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;

namespace TravelApp.BusinessLogic.Auth
{
    /// <summary>
    /// Defines reusable access rules for resources.
    /// </summary>
    public static class AccessRules
    {
        /// <summary>
        /// Requires the current user to be the resource owner or an administrator.
        /// </summary>
        /// <param name="currentUser">The current logged-in user.</param>
        /// <param name="ownerId">The identifier of the resource owner.</param>
        /// <exception cref="TravelAppForbiddenException">Thrown when the current user is neither the owner nor an administrator.</exception>
        public static void RequireCurrentUserIsOwnerOrAdmin(ICurrentUser currentUser, int ownerId, string errorMessage = "Adgang nægtet. Kun ejeren eller en administrator kan se dette.")
        {
            bool currentUserIsAdmin = currentUser.IsAdmin;
            bool currentUserIsNotOwner = currentUser.UserId != ownerId;

            if (currentUserIsNotOwner && currentUserIsAdmin is false)
            {
                throw new TravelAppForbiddenException(errorMessage);
            }
        }
    }
}
