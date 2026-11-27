using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.Repository_Interfaces;
using TravelApp.DataAccess.Data;
using TravelApp.DataAccess.ExternalServices;
using TravelApp.DataAccess.SQLRepositories;

namespace TravelApp.DataAccess.DependencyInjection
{
    /// <summary>Registers the SQL Server context, repositories, and the external locations client.</summary>
    public static class DataAccessServiceCollectionExtensions
    {
        /// <summary>Registers data access services.</summary>
        /// <param name="services">The service collection to register data access in.</param>
        /// <param name="configuration">The application configuration that contains the connection strings.</param>
        /// <returns>The same service collection, so registration can be chained.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the SQL connection string is missing or empty.</exception>
        public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration configuration)
        {
            RegisterDbContext(services, configuration);
            RegisterRepositories(services);
            RegisterExternalApi(services, configuration);
            return services;
        }

        private static void RegisterDbContext(IServiceCollection services, IConfiguration configuration)
        {
            string sqlConnection = configuration["ConnectionStrings:TravelDb"] ?? throw new InvalidOperationException("ConnectionStrings:TravelDb is required.");
            Console.WriteLine(sqlConnection);
            if (string.IsNullOrWhiteSpace(sqlConnection))
            {
                throw new InvalidOperationException("ConnectionStrings:TravelDb cannot be empty.");
            }

            services.AddDbContext<TravelDbContext>(options =>
            {
                options.UseSqlServer(sqlConnection, sql =>
                    sql.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(2),
                        errorNumbersToAdd: null));
            });
        }

        private static void RegisterRepositories(IServiceCollection services)
        {
            services.AddScoped<ILocationsRepository, SqlLocationsRepository>();
            services.AddScoped<ITripRepository, SqlTripRepository>();
            services.AddScoped<IUserRepository, SqlUserRepository>();
            services.AddScoped<IReviewRepository, SqlReviewRepository>();
            services.AddScoped<IUserAccountRepository, SqlUserAccountRepository>();
        }

        /// <summary>Registers the external countries.dev API client.</summary>
        private static void RegisterExternalApi(IServiceCollection services, IConfiguration configuration)
        {
            string externalApiUrl = configuration["ExternalApi:CountriesDev"] ?? throw new InvalidOperationException("ExternalApi:CountriesDev is required.");
            Console.WriteLine(externalApiUrl);
            if (string.IsNullOrWhiteSpace(externalApiUrl))
            {
                throw new InvalidOperationException("ExternalApi:CountriesDev cannot be empty.");
            }

            services.AddHttpClient<IExternalLocationsClient, CountriesDevClient>(
                client =>
                {
                    client.BaseAddress = new Uri(externalApiUrl);
                    client.Timeout = TimeSpan.FromSeconds(10);
                });
        }
    }
}
