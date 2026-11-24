using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Locations.GetContinents
{
    /// <summary>Handles the get continents use case.</summary>
    public class GetContinentsHandler
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>Initializes a new GetContinentsHandler instance.</summary>
        /// <param name="unitOfWork">The unit of work.</param>
        public GetContinentsHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>Retrieves continents.</summary>
        /// <returns>The continents.</returns>
        public async Task<List<GetContinentsResponse>> GetContinentsAsync()
        {
            List<ContinentDTO> continentsFromDb = await _unitOfWork.Locations.GetContinentsAsync();

            List<GetContinentsResponse> continentsResponse = continentsFromDb.Select(continent => new GetContinentsResponse
            {
                Id = continent.Id,
                Name = continent.Name
            }).ToList();

            return continentsResponse;
        }
    }
}
