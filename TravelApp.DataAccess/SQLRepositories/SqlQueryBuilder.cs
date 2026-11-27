using Microsoft.EntityFrameworkCore;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Models;
using TravelApp.DataAccess.Data;

namespace TravelApp.DataAccess.SQLRepositories;

/// <summary>Builds queries for SqlRepositories, for callers that prefer to centralise reusable queries.</summary>
internal static class SqlQueryBuilder
{
    /// <summary>Finds or prepares a city, country, and continent to be later saved using DbContext DbSet AddAsync.</summary>
    /// <param name="context">The database context to use.</param>
    /// <param name="destination">The city to find or prepare.</param>
    /// <returns>The found or prepared city.</returns>
    public static async Task<City> FindOrCreateCityAsync(TravelDbContext context, ImportedCityDTO destination)
    {
        City? city = context.Cities.Local.FirstOrDefault(city => city.ExternalCityId == destination.ExternalCityId);

        city ??= await context.Cities.FirstOrDefaultAsync(city => city.ExternalCityId == destination.ExternalCityId);

        if (city is not null)
        {
            return city;
        }

        Continent? continent = context.Continents.Local.FirstOrDefault(continent => continent.Name == destination.ContinentName);

        continent ??= await context.Continents.FirstOrDefaultAsync(continent => continent.Name == destination.ContinentName);
        if (continent is null)
        {
            continent = new Continent
            {
                Name = destination.ContinentName
            };

            await context.Continents.AddAsync(continent);
        }

        Country? country = context.Countries.Local.FirstOrDefault(country => country.Alpha2Code == destination.CountryCode);

        country ??= await context.Countries.FirstOrDefaultAsync(country => country.Alpha2Code == destination.CountryCode);

        country ??= await context.Countries.FirstOrDefaultAsync(country =>
                country.Alpha2Code == null && country.Name == destination.CountryName);

        if (country is null)
        {
            country = new Country
            {
                Name = destination.CountryName,
                Alpha2Code = destination.CountryCode,
                Continent = continent
            };

            await context.Countries.AddAsync(country);
        }
        else
        {
            country.Alpha2Code = destination.CountryCode;
        }

        city = new City
        {
            Name = destination.CityName,
            ExternalCityId = destination.ExternalCityId,
            Country = country
        };

        await context.Cities.AddAsync(city);

        return city;
    }
}
