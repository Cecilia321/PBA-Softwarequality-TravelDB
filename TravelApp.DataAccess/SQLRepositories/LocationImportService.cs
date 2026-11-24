
using Microsoft.EntityFrameworkCore;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;

namespace TravelApp.DataAccess.SQLRepositories
{
    /// <summary>Finds or creates selected external locations locally.</summary>
    public class LocationImportService
    {
        private readonly TravelDbContext _context;

        public LocationImportService(TravelDbContext context)
        {
            _context = context;
        }

        public async Task<City> FindOrCreateCityAsync(ImportedCityDTO destination)
        {
            // 1. Find an already imported city.
            City? city = _context.Cities.Local.FirstOrDefault(city => city.ExternalCityId == destination.ExternalCityId);

            city ??= await _context.Cities.FirstOrDefaultAsync(city => city.ExternalCityId == destination.ExternalCityId);

            if (city is not null)
            {
                return city;
            }

            // 2. Find or create the continent.
            Continent? continent = _context.Continents.Local.FirstOrDefault(continent => continent.Name == destination.ContinentName);

            continent ??= await _context.Continents.FirstOrDefaultAsync(c => c.Name == destination.ContinentName);
            if (continent is null)
            {
                continent = new Continent
                {
                    Name = destination.ContinentName
                };

                await _context.Continents.AddAsync(continent);
            }

            // 3. Find or create the country.
            Country? country = _context.Countries.Local.FirstOrDefault(country => country.Alpha2Code == destination.CountryCode);

            country ??= await _context.Countries.FirstOrDefaultAsync(country => country.Alpha2Code == destination.CountryCode);

            // Reuse an existing country without an external code.
            country ??= await _context.Countries.FirstOrDefaultAsync(country =>
                    country.Alpha2Code == null && country.Name == destination.CountryName);

            if (country is null)
            {
                country = new Country
                {
                    Name = destination.CountryName,
                    Alpha2Code = destination.CountryCode,
                    Continent = continent
                };

                await _context.Countries.AddAsync(country);
            }
            else
            {
                country.Alpha2Code = destination.CountryCode;
            }

            // 4. Create the city and connect it to the country.
            city = new City
            {
                Name = destination.CityName,
                ExternalCityId = destination.ExternalCityId,
                Country = country
            };

            await _context.Cities.AddAsync(city);

            return city;
        }
    }
}
