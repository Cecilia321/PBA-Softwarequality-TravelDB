using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.UnitOfWork_Interfaces;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.ExternalServices;
using TravelApp.DataAccess.UnitOfWork;

namespace TravelApp.DataAccess.DependencyInjection
{
    /// <summary>Registers database configuration and the provider-neutral Unit of Work factory.</summary>
    public static class DataAccessServiceCollectionExtensions
    {
        /// <summary>Registers data access services.</summary>
        /// <param name="services">The service collection to register data access in.</param>
        /// <param name="configuration">The application configuration that contains the connection strings.</param>
        /// <returns>The same service collection, so registration can be chained.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the SQL connection string is missing or empty.</exception>
        public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration configuration)
        {
            // Register Services
            RegisterDatabaseSelection(services, configuration);
            RegisterUnitOfWorkFactory(services);
            RegisterExternalApi(services);
            return services;
        }
        private static void RegisterDatabaseSelection(IServiceCollection services, IConfiguration configuration)
        {
            // Get ConnectionString from configuration
            string sqlConnection = configuration["ConnectionStrings:TravelDb"] ?? throw new InvalidOperationException("ConnectionStrings:TravelDb is required.");
            Console.WriteLine(sqlConnection);

            if (string.IsNullOrWhiteSpace(sqlConnection))
            {
                throw new InvalidOperationException("ConnectionStrings:TravelDb cannot be empty.");
            }
            else
            {
                services.AddDbContextFactory<TravelDbContext>(options =>
                {
                    options.UseSqlServer(sqlConnection, sql =>
                    sql.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(2),
                        errorNumbersToAdd: null));
                });
            }
            services.AddSingleton(sqlConnection);
        }


        private static void RegisterUnitOfWorkFactory(IServiceCollection services)
        {
            services.AddScoped<IUnitOfWorkFactory, UnitOfWorkFactory>();
        }

        /// <summary>Registers the external countries.dev API client.</summary>
        private static void RegisterExternalApi(IServiceCollection services)
        {
            services.AddHttpClient<IExternalLocationsClient, CountriesDevClient>(
                client =>
                {
                    client.BaseAddress = new Uri("https://countries.dev/");
                    client.Timeout = TimeSpan.FromSeconds(10);
                });
        }
    }
}