using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelApp.API.ExceptionFilters;
using TravelApp.BusinessLogic.DTOs.Pagination;
using TravelApp.BusinessLogic.DTOs.Users;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Handlers.Locations.GetVisitedCities;
using TravelApp.BusinessLogic.Handlers.Locations.GetVisitedCountries;
using TravelApp.BusinessLogic.Handlers.Trips.GetTrip;
using TravelApp.BusinessLogic.Handlers.Users.DeleteUser;
using TravelApp.BusinessLogic.Handlers.Users.GetTravelHistory;
using TravelApp.BusinessLogic.Handlers.Users.GetUserProfile;
using TravelApp.BusinessLogic.Handlers.Users.SetHomeCity;
using TravelApp.BusinessLogic.Handlers.Users.UpdateUser;

namespace TravelApp.API.Controllers
{
    /// <summary>Exposes HTTP endpoints for users.</summary>
    [ApiController]
    [Authorize]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {

        #region GET - User By ID

        /// <summary>Retrieves a user profile.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="getUserProfileHandler">The handler that loads the profile.</param>
        /// <returns>The user profile.</returns>
        /// <exception cref="TravelAppNotFoundException">Thrown when the user does not exist.</exception>
        /// <exception cref="TravelAppForbiddenException">Thrown when the profile is private and the current user is neither the owner nor an administrator.</exception>
        // GET api/users/{userId}
        [HttpGet("{userId:int}")]
        [ProducesResponseType(typeof(UserProfileResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(UnauthorizedResult), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<UserProfileResponse>> GetUser([FromRoute] int userId, [FromServices] GetUserProfileHandler getUserProfileHandler)
        {
            UserProfileResponse result = await getUserProfileHandler.GetUserProfileAsync(userId);

            return Ok(result);
        }

        #endregion

        #region GET - Visited Countries

        /// <summary>Lists unique visited countries from completed trips.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="getVisitedCountriesHandler">The handler that loads the visited countries.</param>
        /// <returns>The visited countries, or no content when the user has none.</returns>
        /// <exception cref="TravelAppNotFoundException">Thrown when the user does not exist.</exception>
        /// <exception cref="TravelAppForbiddenException">Thrown when the profile is private and the current user is neither the owner nor an administrator.</exception>
        // GET api/users/{userId}/visited-countries
        [HttpGet("{userId:int}/visited-countries")]
        [ProducesResponseType(typeof(List<GetVisitedCountriesResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(UnauthorizedResult), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<GetVisitedCountriesResponse>>> GetVisitedCountries([FromRoute] int userId, [FromServices] GetVisitedCountriesHandler getVisitedCountriesHandler)
        {
            List<GetVisitedCountriesResponse> result = await getVisitedCountriesHandler.GetVisitedCountriesAsync(userId);
            return Ok(result);
        }

        #endregion

        #region GET - Visited Cities

        /// <summary>Lists unique visited cities from completed trips.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="getVisitedCitiesHandler">The handler that loads the visited cities.</param>
        /// <returns>The visited cities.</returns>
        /// <exception cref="TravelAppNotFoundException">Thrown when the user does not exist.</exception>
        /// <exception cref="TravelAppForbiddenException">Thrown when the current user cannot view the cities.</exception>
        // GET api/users/{userId}/visited-cities
        [HttpGet("{userId:int}/visited-cities")]
        [ProducesResponseType(typeof(List<GetVisitedCitiesResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(UnauthorizedResult), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<GetVisitedCitiesResponse>>> GetVisitedCities([FromRoute] int userId, [FromServices] GetVisitedCitiesHandler getVisitedCitiesHandler)
        {
            List<GetVisitedCitiesResponse> result = await getVisitedCitiesHandler.GetVisitedCitiesAsync(userId);
            return Ok(result);
        }

        #endregion

        #region GET - Trips

        /// <summary>Lists a user's trips.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="handler">The handler that loads the trips.</param>
        /// <param name="countryId">The country identifier to filter by.</param>
        /// <param name="continentId">The continent identifier to filter by.</param>
        /// <param name="pageNumber">The page number, starting from 1.</param>
        /// <returns>The user's trips.</returns>
        // GET api/users/{userId}/trips
        [HttpGet("{userId:int}/trips")]
        [ProducesResponseType(typeof(PagedResultDTO<GetTripsResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(UnauthorizedResult), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<PagedResultDTO<GetTripsResponse>>> GetUserTrips(
            [FromRoute] int userId,
            [FromServices] GetTripsHandler handler,
            [FromQuery] int? countryId = null,
            [FromQuery] int? continentId = null,
            [FromQuery] int pageNumber = 1)
        {
            PagedResultDTO<GetTripsResponse> result = await handler.GetTripsAsync(countryId, continentId, pageNumber, userId);
            return Ok(result);
        }

        #endregion

        #region GET - Travel History

        /// <summary>Lists destination visits from the user's completed trips.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="getTravelHistoryHandler">The handler that loads the travel history.</param>
        /// <returns>The visits, newest end date first.</returns>
        /// <exception cref="TravelAppNotFoundException">Thrown when the user does not exist.</exception>
        /// <exception cref="TravelAppForbiddenException">Thrown when the current user cannot view the history.</exception>
        // GET api/users/{userId}/travel-history
        [HttpGet("{userId:int}/travel-history")]
        [ProducesResponseType(typeof(List<GetTravelHistoryResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(UnauthorizedResult), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<GetTravelHistoryResponse>>> GetTravelHistory([FromRoute] int userId, [FromServices] GetTravelHistoryHandler getTravelHistoryHandler)
        {
            List<GetTravelHistoryResponse> result = await getTravelHistoryHandler.GetTravelHistoryAsync(userId);
            return Ok(result);
        }

        #endregion

        #region PUT - Update User

        /// <summary>Updates a user profile and returns the persisted user.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="request">The updated user details.</param>
        /// <param name="updateUserHandler">The handler that updates the user.</param>
        /// <returns>The updated user.</returns>
        /// <exception cref="TravelAppForbiddenException">Thrown when the current user cannot update the user.</exception>
        /// <exception cref="TravelAppNotFoundException">Thrown when the user does not exist.</exception>
        /// <exception cref="TravelAppValidationException">Thrown when the home city does not exist, or when the first name, last name, and privacy are all null.</exception>
        // PUT api/users/{userId}
        [HttpPut("{userId:int}")]
        [ProducesResponseType(typeof(UpdateUserResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(UnauthorizedResult), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<UpdateUserResponse>> UpdateUser([FromRoute] int userId, [FromBody] UpdateUserRequest request, [FromServices] UpdateUserHandler updateUserHandler)
        {
            UpdateUserResponse result = await updateUserHandler.UpdateUserAsync(userId, request);

            return Ok(result);
        }

        #endregion

        #region DELETE - User

        /// <summary>Deletes a user.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="deleteUserHandler">The handler that deletes the user.</param>
        /// <returns>An empty response when the user is deleted.</returns>
        /// <exception cref="TravelAppForbiddenException">Thrown when the current user cannot delete the user.</exception>
        /// <exception cref="TravelAppNotFoundException">Thrown when the user does not exist.</exception>
        // DELETE api/users/{userId}
        [HttpDelete("{userId:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(UnauthorizedResult), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteUser([FromRoute] int userId, [FromServices] DeleteUserHandler deleteUserHandler)
        {
            await deleteUserHandler.DeleteUserAsync(userId);

            return NoContent();
        }

        #endregion

        /// <summary>Sets a user's home city from countries.dev.</summary>
        [HttpPut("{userId:int}/home-city")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SetHomeCity([FromRoute] int userId,
            [FromBody] SetHomeCityRequest request, [FromServices] SetHomeCityHandler handler)
        {
            await handler.SetHomeCityAsync(userId, request.ExternalCityId);
            return NoContent();
        }
    }
}