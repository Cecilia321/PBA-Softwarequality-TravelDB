using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.Repository_Interfaces;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.SQLRepositories;
using TravelApp.DataAccess.UnitOfWork;

namespace TravelApp.DataAccess.DependencyInjection;

/// <summary>Registers the application's data access services.</summary>
public static class DataAccessServiceCollectionExtensions
{
    /// <summary>Registers the database context, repositories and unit of work.</summary>
    public static IServiceCollection AddTravelDataAccess(this IServiceCollection services, IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("TravelDb") ?? throw new InvalidOperationException("Konfigurér ConnectionStrings:TravelDb.");

        services.AddDbContext<TravelDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<ILocationsRepository, SqlLocationsRepository>();
        services.AddScoped<ITripRepository, SqlTripRepository>();
        services.AddScoped<IUserRepository, SqlUserRepository>();
        services.AddScoped<IReviewRepository, SqlReviewRepository>();
        services.AddScoped<IUserAccountRepository, SqlUserAccountRepository>();

        services.AddScoped<IUnitOfWork, SqlUnitOfWork>();

        return services;
    }
}