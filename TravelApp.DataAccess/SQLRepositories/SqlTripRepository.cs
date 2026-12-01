using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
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


        /// <summary>Initializes a new instance of the <see cref="SqlTripRepository"/> class.</summary>
        public SqlTripRepository(TravelDbContext context)
        {
            _context = context;
        }

        #region Create
        /// <summary>Creates a new trip for a user.</summary>
        public async Task<int> CreateTripForUserAsync(CreateTripDTO trip, int userId)
        {
            Trip entity = new Trip
            {
                UserId = userId,
                StartDate = trip.StartDate,
                EndDate = trip.EndDate,
                PlanNotes = trip.PlanNotes,
                ExperienceNotes = trip.ExperienceNotes,
                IsCompleted = trip.IsCompleted,
                Status = trip.Status
            };
            await _context.Trips.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity.Id;
        }

        /// <inheritdoc />
        public async Task<int> CreateTripForUserAndAddCitiesInATranscationAsync(CreateTripDTO trip, int userId, IReadOnlyList<ImportedCityDTO> destinations)
        {
            IExecutionStrategy strategy = _context.Database.CreateExecutionStrategy();

            int createdTripId = await strategy.ExecuteAsync(async () => await SaveTripAndDestinationsAsync(trip, userId, destinations));

            return createdTripId;
        }

        /// <summary>Saves the trip and its destinations, and rolls both back when a destination cannot be saved.</summary>
        private async Task<int> SaveTripAndDestinationsAsync(CreateTripDTO trip, int userId, IReadOnlyList<ImportedCityDTO> destinations)
        {
            await using IDbContextTransaction transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                int tripId = await CreateTripForUserAsync(trip, userId);

                foreach (ImportedCityDTO destination in destinations)
                {
                    await AddCityToTripAsync(tripId, destination);
                }

                await transaction.CommitAsync();
                return tripId;
            }
            catch
            {
                _context.ChangeTracker.Clear();
                throw;
            }
        }
        #endregion

        #region Read All for user
        /// <summary>Retrieves trip summaries for a user with optional filtering by country and continent.</summary>
        public async Task<PagedResultDTO<TripSummaryDTO>> GetSummariesByUserAsync(int userId, int? countryId, int? continentId, int pageNumber, int pageSize)
        {
            IQueryable<Trip>? trips = _context.Trips.AsNoTracking().Where(trip => trip.UserId == userId);
         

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
                    DurationDays = _context.VwTripOverviews
                        .Where(overview => overview.TripId == trip.Id)
                        .Select(overview => overview.DurationDays ?? 0)
                        .FirstOrDefault(),
                    IsCompleted = trip.IsCompleted,
                    Status = trip.Status,
                    PlanNotes = trip.PlanNotes,
                    ExperienceNotes = trip.ExperienceNotes,
                    UserId = trip.UserId,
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

            int durationDays = await _context.VwTripOverviews
                .AsNoTracking()
                .Where(overview => overview.TripId == tripId)
                .Select(overview => overview.DurationDays ?? 0)
                .FirstOrDefaultAsync();

            TripDetailsDTO result = new TripDetailsDTO
            {
                Id = trip.Id,
                StartDate = trip.StartDate,
                EndDate = trip.EndDate,
                DurationDays = durationDays,
                IsCompleted = trip.IsCompleted,
                Status = trip.Status,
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
                throw new TravelAppNotFoundException($"Rejse {tripId} blev ikke fundet.");
            }
            if (update.StartDate is not null)
            {
                trip.StartDate = update.StartDate;
            }
            if (update.EndDate is not null)
            {
                trip.EndDate = update.EndDate;
            }
            if (update.Status is not null)
            {
                trip.Status = update.Status.Value;
                trip.IsCompleted = update.Status.Value == TripStatus.Completed;
            }
            else if (update.IsCompleted is not null)
            {
                trip.IsCompleted = update.IsCompleted.Value;

                if (trip.IsCompleted)
                {
                    trip.Status = TripStatus.Completed;
                }
                else if (trip.Status == TripStatus.Completed)
                {
                    trip.Status = TripStatus.Planned;
                }
            }
            if (update.PlanNotes is not null)
            {
                trip.PlanNotes = update.PlanNotes;
            }
            if (update.ExperienceNotes is not null)
            {
                trip.ExperienceNotes = update.ExperienceNotes;
            }

            await _context.SaveChangesAsync();
        }
        #endregion

        #region Delete
        /// <summary>Deletes a trip.</summary>
        public async Task DeleteAsync(int tripId)
        {
            Trip? trip = await _context.Trips.FirstOrDefaultAsync(trip => trip.Id == tripId);

            if (trip is null)
            {
                throw new TravelAppNotFoundException($"Rejse {tripId} blev ikke fundet.");
            }
            _context.Trips.Remove(trip);
            await _context.SaveChangesAsync();
        }
        #endregion

        #region Stops in trip

        /// <summary>Saves a city on a trip, including the city when it is not stored yet.</summary>
        public async Task AddCityToTripAsync(int tripId, ImportedCityDTO destination)
        {
            Trip trip = await _context.Trips
                .Include(trip => trip.Cities)
                .FirstOrDefaultAsync(trip => trip.Id == tripId) ?? throw new TravelAppNotFoundException("Rejsen blev ikke fundet.");

            City city = await SqlQueryBuilder.FindOrCreateCityAsync(_context, destination);

            if (trip.Cities.Any(existing => existing == city ||
                (existing.ExternalCityId.HasValue && existing.ExternalCityId == city.ExternalCityId)))
            {
                throw new TravelAppConflictException("Byen er allerede en del af rejsen.");
            }

            trip.Cities.Add(city);
            await _context.SaveChangesAsync();
        }

        /// <summary>Removes a city from a trip.</summary>
        public async Task RemoveCityFromTripAsync(int tripId, int cityId)
        {
            Trip trip = await _context.Trips.Include(trip => trip.Cities)
                .FirstOrDefaultAsync(trip => trip.Id == tripId) ?? throw new TravelAppNotFoundException("Rejsen blev ikke fundet.");

            City? city = trip.Cities.FirstOrDefault(c => c.Id == cityId);

            if (city is null)
            {
                throw new TravelAppNotFoundException("Byen er ikke en del af rejsen.");
            }

            trip.Cities.Remove(city);
            await _context.SaveChangesAsync();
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

        /// <summary>Loads the owner and destination count for adding a city to a trip.</summary>
        public async Task<AddTripPrepInfoDTO?> GetAddTripPrepInfoAsync(int tripId)
        {
            return await _context.Trips
                .AsNoTracking()
                .Where(trip => trip.Id == tripId)
                .Select(trip => new AddTripPrepInfoDTO
                {
                    OwnerId = trip.UserId,
                    CityCount = trip.Cities.Count
                })
                .FirstOrDefaultAsync();
        }
        #endregion
    }
}