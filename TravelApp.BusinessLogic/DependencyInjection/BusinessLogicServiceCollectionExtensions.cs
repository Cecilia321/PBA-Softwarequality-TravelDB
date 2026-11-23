using Microsoft.Extensions.DependencyInjection;
using TravelApp.BusinessLogic.Handlers.Accounts.Login;
using TravelApp.BusinessLogic.Handlers.Accounts.Register;

namespace TravelApp.BusinessLogic.DependencyInjection;

public static class BusinessLogicServiceCollectionExtensions
{
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services)
    {
        services.AddScoped<RegisterHandler>();
        services.AddScoped<LoginHandler>();
        services.AddSingleton<TimeProvider>(TimeProvider.System);

        return services;
    }
}