using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.UnitOfWork_Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Locations.GetCities
{
    /// <summary>Handles the get cities use case.</summary>
    public class GetCitiesHandler
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;

        /// <summary>Initializes a new GetCitiesHandler instance.</summary>
        /// <param name="unitOfWorkFactory">The unit of work factory.</param>
        public GetCitiesHandler(IUnitOfWorkFactory unitOfWorkFactory)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
        }

        /// <summary>Retrieves cities.</summary>
        /// <param name="request">The filter and sort options.</param>
        /// <returns>The matching cities.</returns>
        /// <exception cref="TravelAppValidationException">Thrown when the search text is empty.</exception>
        public async Task<List<GetCitiesResponse>> GetCitiesAsync(GetCitiesRequest request)
        {
            if (request.Search is not null && string.IsNullOrWhiteSpace(request.Search))
            {
                throw new TravelAppValidationException("City search cannot be empty.");
            }

            GetCitiesFilterDTO filter = new GetCitiesFilterDTO
            {
                CountryId = request.CountryId,
                Search = request.Search?.Trim(),
                Descending = request.Descending
            };

            await using IUnitOfWork unitOfWork = _unitOfWorkFactory.Create();

            List<CityDTO> citiesFromDb = await unitOfWork.Locations.GetCitiesAsync(filter);

            List<GetCitiesResponse> cities = citiesFromDb.Select(city => new GetCitiesResponse
            {
                Id = city.Id,
                CountryId = city.CountryId,
                Name = city.Name
            }).ToList();

            return cities;
        }
    }
}
