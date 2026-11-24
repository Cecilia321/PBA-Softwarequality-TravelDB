using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.UnitOfWork_Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Locations.CreateCity
{
    /// <summary>Handles the create city use case.</summary>
    public class CreateCityHandler
    {
        private readonly IUnitOfWorkFactory _unitOfWork;

        /// <summary>Initializes a new CreateCityHandler instance.</summary>
        /// <param name="unitOfWork">The unit of work factory.</param>
        public CreateCityHandler(IUnitOfWorkFactory unitOfWork)  
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>Creates a city and returns the persisted result.</summary>
        /// <param name="request">The city to create.</param>
        /// <returns>The created city.</returns>
        /// <exception cref="TravelAppNotFoundException">Thrown when the country does not exist.</exception>
        public async Task CreateCityAsync(CreateCityRequest request)
        {
            bool countryExists = await _unitOfWork.Locations.CountryExistsAsync(request.CountryId);
            if (countryExists is false)
            {
                throw new TravelAppNotFoundException($"Country with ID {request.CountryId} was not found.");
            }

            CreateCityDTO city = new CreateCityDTO
            {
                Name = request.Name.Trim(),
                CountryId = request.CountryId
            };


            await _unitOfWork.Locations.CreateCityAsync(city);

            await _unitOfWork.CommitAsync();
        }
    }
}
