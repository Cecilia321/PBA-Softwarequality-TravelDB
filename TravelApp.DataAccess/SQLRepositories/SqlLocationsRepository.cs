using Microsoft.EntityFrameworkCore;
using TravelApp.BusinessLogic.DTOs.Locations;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;

namespace TravelApp.DataAccess.SQLRepositories
{
    /// <summary>Implements database operations for cities, countries, and continents using Entity Framework Core.</summary>
    public class SqlLocationsRepository : ILocationsRepository
    {
        private readonly TravelDbContext _context;

        /// <summary>Initializes a new instance of the <see cref="SqlLocationsRepository"/> class.</summary>
        /// <param name="context">The Entity Framework Core context connected to SQL Server.</param>
        public SqlLocationsRepository(TravelDbContext context)
        {
            _context = context;
        }

        #region Create - Cities

        /// <inheritdoc />
        public async Task CreateCityAsync(CreateCityDTO city)
        {
            City entity = new City
            {
                Name = city.Name,
                CountryId = city.CountryId
            };

            await _context.Cities.AddAsync(entity);
        }

        #endregion

        #region Read - All Cities, Countries & Continents

        /// <inheritdoc />
        public async Task<List<CityDTO>> GetCitiesAsync(GetCitiesFilterDTO filter)
        {
            IQueryable<City> cities = _context.Cities.AsNoTracking();

            if (filter.CountryId.HasValue)
            {
                int countryId = filter.CountryId.Value;
                cities = cities.Where(city => city.CountryId == countryId);
            }

            if (filter.Search is not null)
            {
                string search = filter.Search;
                cities = cities.Where(city => city.Name.Contains(search));
            }

            IOrderedQueryable<City> orderedCities = filter.Descending
                ? cities.OrderByDescending(city => city.Name).ThenBy(city => city.Id)
                : cities.OrderBy(city => city.Name).ThenBy(city => city.Id);

            Console.WriteLine(_context.Database.GetConnectionString());
            List<CityDTO> result = await orderedCities.Select(city => new CityDTO
            {
                Id = city.Id,
                Name = city.Name,
                CountryId = city.CountryId
            })
                .ToListAsync();

            return result;
        }

        /// <inheritdoc />
        public async Task<List<CountryDTO>> GetCountriesAsync(int? continentId)
        {
            IQueryable<Country> countries = _context.Countries.AsNoTracking();

            if (continentId.HasValue)
            {
                int selectedContinentId = continentId.Value;
                countries = countries.Where(country => country.ContinentId == selectedContinentId);
            }

            List<CountryDTO> result = await countries
                .OrderBy(country => country.Name)
                .Select(country => new CountryDTO
                {
                    Id = country.Id,
                    Name = country.Name,
                    ContinentId = country.ContinentId
                })
                .ToListAsync();

            return result;
        }

        /// <inheritdoc />
        public async Task<List<ContinentDTO>> GetContinentsAsync()
        {
            List<ContinentDTO> result = await _context.Continents.AsNoTracking()
                .OrderBy(continent => continent.Name)
                .Select(continent => new ContinentDTO
                {
                    Id = continent.Id,
                    Name = continent.Name
                })
                .ToListAsync();

            return result;
        }

        #endregion

        #region Read - By-ID Cities & Stats

        /// <inheritdoc />
        public async Task<CityDTO?> GetCityAsync(int cityId)
        {
            CityDTO? cityData = await _context.Cities.AsNoTracking()
                .Where(city => city.Id == cityId)
                .Select(city => new CityDTO
                {
                    Id = city.Id,
                    Name = city.Name,
                    CountryId = city.CountryId
                })
                .FirstOrDefaultAsync();

            return cityData;
        }

        /// <inheritdoc />
        public async Task<DestinationStatsDTO?> GetCityStatsAsync(int cityId)
        {
            DestinationStatsDTO? cityStats = await _context.VwDestinationStats
                .AsNoTracking()
                .Where(stats => stats.CityId == cityId)
                .Select(stats => new DestinationStatsDTO
                {
                    CityId = stats.CityId,
                    City = stats.City,
                    Country = stats.Country,
                    Continent = stats.Continent,
                    TripCount = stats.TripCount,
                    CompletedTripCount = stats.CompletedTripCount,
                    AvgStars = stats.AvgStars
                })
                .FirstOrDefaultAsync();

            return cityStats;
        }

        #endregion

        #region Validation - Cities & Countries

        /// <inheritdoc />
        public async Task<bool> CityExistsAsync(int cityId)
        {
            bool cityExists = await _context.Cities.AnyAsync(city => city.Id == cityId);

            return cityExists;
        }

        /// <inheritdoc />
        public async Task<bool> CountryExistsAsync(int countryId)
        {
            bool countryExists = await _context.Countries.AnyAsync(country => country.Id == countryId);

            return countryExists;
        }

        #endregion
    }
}
