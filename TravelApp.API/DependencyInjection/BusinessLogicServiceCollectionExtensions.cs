using Microsoft.Extensions.DependencyInjection;
using TravelApp.BusinessLogic.Handlers.Locations.CreateCity;
using TravelApp.BusinessLogic.Handlers.Locations.GetCities;
using TravelApp.BusinessLogic.Handlers.Locations.GetCity;
using TravelApp.BusinessLogic.Handlers.Locations.GetCityStats;
using TravelApp.BusinessLogic.Handlers.Locations.GetContinents;
using TravelApp.BusinessLogic.Handlers.Locations.GetCountries;
using TravelApp.BusinessLogic.Handlers.Locations.GetVisitedCountries;
using TravelApp.BusinessLogic.Handlers.Reviews.CreateReview;
using TravelApp.BusinessLogic.Handlers.Reviews.GetReview;
using TravelApp.BusinessLogic.Handlers.Trips.CreateTrip;
using TravelApp.BusinessLogic.Handlers.Trips.DeleteTrip;
using TravelApp.BusinessLogic.Handlers.Trips.GetTrip;
using TravelApp.BusinessLogic.Handlers.Trips.TripCity;
using TravelApp.BusinessLogic.Handlers.Trips.UpdateTrip;
using TravelApp.BusinessLogic.Handlers.Users.DeleteUser;
using TravelApp.BusinessLogic.Handlers.Users.GetUserProfile;
using TravelApp.BusinessLogic.Handlers.Users.UpdateUser;
using TravelApp.BusinessLogic.Handlers.Reviews.GetReviews;
using TravelApp.BusinessLogic.Handlers.Reviews.UpdateReviews;
using TravelApp.BusinessLogic.Handlers.Reviews.DeleteReviews;

namespace TravelApp.BusinessLogic.DependencyInjection
{
    /// <summary>Registers application handlers grouped by feature.</summary>
    public static class BusinessLogicServiceCollectionExtensions
    {
        /// <summary>Adds business logic services to the service collection.</summary>
        /// <param name="services">The service collection to register handlers in.</param>
        /// <returns>The same service collection, so registration can be chained in Program.cs.</returns>
        public static IServiceCollection AddBusinessLogic(this IServiceCollection services)
        {
            RegisterLocations(services);
            RegisterUsers(services);
            RegisterTrips(services);
            RegisterReviews(services);
            return services;
        }


        private static void RegisterLocations(IServiceCollection services)
        {
            services.AddScoped<CreateCityHandler>();
            services.AddScoped<GetCitiesHandler>();
            services.AddScoped<GetCityHandler>();
            services.AddScoped<GetContinentsHandler>();
            services.AddScoped<GetCountriesHandler>();
            services.AddScoped<GetCityStatsHandler>();
            services.AddScoped<GetVisitedCountriesHandler>();
        }
        private static void RegisterUsers(IServiceCollection services)
        {
            services.AddScoped<DeleteUserHandler>();
            services.AddScoped<GetUserProfileHandler>();
            services.AddScoped<UpdateUserHandler>();
        }

        private static void RegisterTrips(IServiceCollection services)
        {
            services.AddScoped<CreateTripHandler>();
            services.AddScoped<GetTripsHandler>();
            services.AddScoped<GetTripHandler>();
            services.AddScoped<UpdateTripHandler>();
            services.AddScoped<DeleteTripHandler>();
            services.AddScoped<TripCityHandler>();
        }

        private static void RegisterReviews(IServiceCollection services)
        {
            services.AddScoped<GetReviewHandler>();
            services.AddScoped<GetReviewsHandler>();
            services.AddScoped<CreateReviewHandler>();
            services.AddScoped<UpdateReviewHandler>();
            services.AddScoped<DeleteReviewHandler>();
        }
    }
}
