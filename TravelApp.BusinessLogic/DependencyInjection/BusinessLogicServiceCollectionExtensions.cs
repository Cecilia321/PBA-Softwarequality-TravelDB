using Microsoft.Extensions.DependencyInjection;
using TravelApp.BusinessLogic.Handlers.Accounts.Login;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;
using TravelApp.BusinessLogic.Handlers.ExternalLocations;
using TravelApp.BusinessLogic.Handlers.ExternalLocations.SearchExternalCities;
using TravelApp.BusinessLogic.Handlers.Locations.GetCities;
using TravelApp.BusinessLogic.Handlers.Locations.GetCity;
using TravelApp.BusinessLogic.Handlers.Locations.GetCityStats;
using TravelApp.BusinessLogic.Handlers.Locations.GetContinents;
using TravelApp.BusinessLogic.Handlers.Locations.GetCountries;
using TravelApp.BusinessLogic.Handlers.Locations.GetVisitedCountries;
using TravelApp.BusinessLogic.Handlers.Reviews.CreateReview;
using TravelApp.BusinessLogic.Handlers.Reviews.DeleteReviews;
using TravelApp.BusinessLogic.Handlers.Reviews.GetReview;
using TravelApp.BusinessLogic.Handlers.Reviews.GetReviews;
using TravelApp.BusinessLogic.Handlers.Reviews.UpdateReviews;
using TravelApp.BusinessLogic.Handlers.Trips.CreateTrip;
using TravelApp.BusinessLogic.Handlers.Trips.DeleteTrip;
using TravelApp.BusinessLogic.Handlers.Trips.GetTrip;
using TravelApp.BusinessLogic.Handlers.Trips.TripCity;
using TravelApp.BusinessLogic.Handlers.Trips.UpdateTrip;
using TravelApp.BusinessLogic.Handlers.Users.DeleteUser;
using TravelApp.BusinessLogic.Handlers.Users.GetUserProfile;
using TravelApp.BusinessLogic.Handlers.Users.SetHomeCity;
using TravelApp.BusinessLogic.Handlers.Users.UpdateUser;

namespace TravelApp.BusinessLogic.DependencyInjection;

/// <summary>Registers the application's business logic services.</summary>
public static class BusinessLogicServiceCollectionExtensions
{
    /// <summary>Registers all business logic handlers and shared services.</summary>
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services)
    {
        services.AddSingleton<TimeProvider>(TimeProvider.System);

        RegisterAccounts(services);
        RegisterLocations(services);
        RegisterReviews(services);
        RegisterTrips(services);
        RegisterUsers(services);


        return services;
    }

    /// <summary>Registers the account handlers.</summary>
    private static void RegisterAccounts(IServiceCollection services)
    {
        services.AddScoped<RegisterHandler>();
        services.AddScoped<LoginHandler>();
    }

    /// <summary>Registers the location handlers.</summary>
    private static void RegisterLocations(IServiceCollection services)
    {
        services.AddScoped<GetCitiesHandler>();
        services.AddScoped<GetCityHandler>();
        services.AddScoped<GetCityStatsHandler>();
        services.AddScoped<GetContinentsHandler>();
        services.AddScoped<GetCountriesHandler>();
        services.AddScoped<GetVisitedCountriesHandler>();
        // External API integration
        services.AddScoped<GetExternalCityAndCountryHandler>();
        services.AddScoped<SearchExternalCitiesHandler>();
    }

    /// <summary>Registers the review handlers.</summary>
    private static void RegisterReviews(IServiceCollection services)
    {
        services.AddScoped<CreateReviewHandler>();
        services.AddScoped<DeleteReviewHandler>();
        services.AddScoped<GetReviewHandler>();
        services.AddScoped<GetReviewsHandler>();
        services.AddScoped<UpdateReviewHandler>();
    }

    /// <summary>Registers the trip handlers.</summary>
    private static void RegisterTrips(IServiceCollection services)
    {
        services.AddScoped<CreateTripHandler>();
        services.AddScoped<DeleteTripHandler>();
        services.AddScoped<GetTripHandler>();
        services.AddScoped<GetTripsHandler>();
        services.AddScoped<TripCityHandler>();
        services.AddScoped<UpdateTripHandler>();
    }

    /// <summary>Registers the user handlers.</summary>
    private static void RegisterUsers(IServiceCollection services)
    {
        services.AddScoped<DeleteUserHandler>();
        services.AddScoped<GetUserProfileHandler>();
        services.AddScoped<UpdateUserHandler>();
        services.AddScoped<SetHomeCityHandler>();
    }


}