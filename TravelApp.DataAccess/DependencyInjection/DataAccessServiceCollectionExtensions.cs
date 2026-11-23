using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.DataAccess.Auth;
using TravelApp.DataAccess.Data;

namespace TravelApp.DataAccess.DependencyInjection;

public static class DataAccessServiceCollectionExtensions
{
    public static IServiceCollection AddTravelDataAccess(this IServiceCollection services, IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("TravelDb") ?? throw new InvalidOperationException("Konfigurér ConnectionStrings:TravelDb.");

        services.AddDbContext<TravelDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<IUserAccountRepository, UserAccountRepository>();

        return services;
    }
}