using Microsoft.EntityFrameworkCore;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.DTOs.Pagination;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Exceptions.SpecificCustomException;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;

namespace TravelApp.DataAccess.SQLRepositories
{
    /// <summary>SQL repository for managing trip data.</summary>
    public class SqlTripRepository : ITripRepository
    {
        private readonly TravelDbContext _context;
        private readonly LocationImportService _locationImportService;


        /// <summary>Initializes a new instance of the <see cref="SqlTripRepository"/> class.</summary>
        public SqlTripRepository(TravelDbContext context, LocationImportService locationImportService)
        {
            _context = context;
            _locationImportService = locationImportService;
        }

        #region Create
        /// <summary>Creates a new trip for a user.</summary>
        public async Task CreateTripForUserAsync(CreateTripDTO trip, int userId)
        {
            Trip entity = new Trip
            {
                UserId = userId,
                StartDate = trip.StartDate,
                EndDate = trip.EndDate,
                PlanNotes = trip.PlanNotes,
                IsCompleted = trip.IsCompleted
            };
            await _context.Trips.AddAsync(entity);
        }
        #endregion

        #region Read All for user
        /// <summary>Retrieves trip summaries for a user with optional filtering by country and continent.</summary>
        public async Task<PagedResultDTO<TripSummaryDTO>> GetSummariesByUserAsync(int userId, int? countryId, int? continentId, int pageNumber, int pageSize)
        {
            IQueryable<Trip> trips = _context.Trips.AsNoTracking().Where(trip => trip.UserId == userId);

            if (countryId.HasValue)
            {
                trips = trips.Where(trip => trip.Cities.Any(city => city.CountryId == countryId.Value));
            }

            if (continentId.HasValue)
            {
                trips = trips.Where(trip => trip.Cities.Any(city => city.Country.ContinentId == continentId.Value));
            }

            int totalCount = await trips.CountAsync();


            List<TripSummaryDTO> items = await trips.OrderByDescending(trip => trip.StartDate).ThenByDescending(trip => trip.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(trip => new TripSummaryDTO
                {
                    Id = trip.Id,
                    StartDate = trip.StartDate,
                    EndDate = trip.EndDate,
                    IsCompleted = trip.IsCompleted,
                    PlanNotes = trip.PlanNotes,
                    ExperienceNotes = trip.ExperienceNotes,

                    Cities = trip.Cities
                    .Select(city => new TripCitySummaryDTO
                    {
                        Id = city.Id,
                        Name = city.Name
                    })
                    .ToList()
                })
                .AsSplitQuery()
                .ToListAsync();

            return new PagedResultDTO<TripSummaryDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
        #endregion

        #region Read By Id
        /// <summary>Retrieves trip relations for a trip.</summary>
        public async Task<TripDetailsDTO?> GetDetailsAsync(int tripId)
        {
            Trip? trip = await _context.Trips.AsNoTracking()
                .Include(trip => trip.Cities)
                .ThenInclude(city => city.Country).ThenInclude(country => country.Continent)
                .AsSplitQuery()
                .FirstOrDefaultAsync(trip => trip.Id == tripId);

            if (trip is null)
            {
                return null;
            }

            List<TripDestinationDTO> cities = trip.Cities.Select(city => new TripDestinationDTO
            {
                Id = city.Id,
                City = city.Name,
                Country = city.Country.Name,
                Continent = city.Country.Continent.Name
            }).ToList();

            TripDetailsDTO result = new TripDetailsDTO
            {
                Id = trip.Id,
                StartDate = trip.StartDate,
                EndDate = trip.EndDate,
                IsCompleted = trip.IsCompleted,
                PlanNotes = trip.PlanNotes,
                ExperienceNotes = trip.ExperienceNotes,
                Cities = cities
            };
            return result;
        }
        #endregion

        #region Update
        /// <summary>Updates the details of a trip.</summary>
        public async Task UpdateAsync(int tripId, UpdateTripDTO update)
        {
            Trip? trip = await _context.Trips.FirstOrDefaultAsync(trip => trip.Id == tripId);
            if (trip is null)
            {
                throw new TravelAppNotFoundException($"Trip {tripId} was not found.");
            }
            if (update.StartDate is not null)
            {
                trip.StartDate = update.StartDate;
            }
            if (update.EndDate is not null)
            {
                trip.EndDate = update.EndDate;
            }
            if (update.IsCompleted is not null)
            {
                trip.IsCompleted = update.IsCompleted.Value;
            }
            if (update.PlanNotes is not null)
            {
                trip.PlanNotes = update.PlanNotes;
            }
            if (update.ExperienceNotes is not null)
            {
                trip.ExperienceNotes = update.ExperienceNotes;
            }
        }
        #endregion

        #region Delete
        /// <summary>Deletes a trip.</summary>
        public async Task DeleteAsync(int tripId)
        {
            Trip? trip = await _context.Trips.FirstOrDefaultAsync(trip => trip.Id == tripId);

            if (trip is null)
            {
                throw new TravelAppNotFoundException($"Trip {tripId} was not found.");
            }
            _context.Trips.Remove(trip);
        }
        #endregion

        #region Stops in trip
        /// <summary>Adds an external city to a trip.</summary>
        public async Task AddExternalCityToTripAsync(
            int tripId, ImportedCityDTO destination)
        {
            Trip trip = await _context.Trips.Include(trip => trip.Cities)
                .FirstOrDefaultAsync(trip => trip.Id == tripId)
                ?? throw new TravelAppNotFoundException($"Trip {tripId} was not found.");

            if (trip.Cities.Any(city => city.ExternalCityId == destination.ExternalCityId))
            {
                throw new TravelAppConflictException("City is already part of the trip.");
            }

            City city = await _locationImportService.FindOrCreateCityAsync(destination);

            if (trip.Cities.Any(existing => existing.Id == city.Id))
            {
                throw new TravelAppConflictException("City is already part of the trip.");
            }

            trip.Cities.Add(city);
        }

        /// <summary>Adds a city to a trip.</summary>
        public async Task AddCityToTripAsync(int tripId, int cityId)
        {
            Trip trip = await _context.Trips.Include(trip => trip.Cities)
                .FirstOrDefaultAsync(trip => trip.Id == tripId) ?? throw new TravelAppNotFoundException("Trip was not found.");

            City city = await _context.Cities.FindAsync(cityId) ?? throw new TravelAppNotFoundException("City was not found.");

            if (trip.Cities.Any(city => city.Id == cityId))
            {
                throw new TravelAppConflictException("City is already part of the trip.");
            }

            trip.Cities.Add(city);
        }

        /// <summary>Removes a city from a trip.</summary>
        public async Task RemoveCityFromTripAsync(int tripId, int cityId)
        {
            Trip trip = await _context.Trips.Include(trip => trip.Cities)
                .FirstOrDefaultAsync(trip => trip.Id == tripId) ?? throw new TravelAppNotFoundException("Trip was not found.");

            City? city = trip.Cities.FirstOrDefault(c => c.Id == cityId);

            if (city is null)
            {
                throw new TravelAppNotFoundException("City is not part of the trip.");
            }

            trip.Cities.Remove(city);
        }
        #endregion

        #region Access and relations
        public async Task<int?> GetTripOwnerIdAsync(int tripId)
        {
            return await _context.Trips
                .AsNoTracking()
                .Where(trip => trip.Id == tripId)
                .Select(trip => (int?)trip.UserId)
                .FirstOrDefaultAsync();
        }
        #endregion
    }
}