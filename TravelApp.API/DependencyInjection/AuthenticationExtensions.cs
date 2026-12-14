using Microsoft.AspNetCore.Authentication.Cookies;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.Auth.IAccountPasswordHasher.cs;

namespace TravelApp.API.DependencyInjection;

/// <summary>Configures authentication and authorization for TravelApp.</summary>
public static class AuthenticationExtensions
{
    /// <summary>Registers authentication services and cookie sessions.</summary>    
    public static void AddTravelAppAuthentication(this WebApplicationBuilder builder)
    {
        var services = builder.Services;

        const string scheme =
            CookieAuthenticationDefaults.AuthenticationScheme;

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<IAuthSignInService, AuthSignInService>();

        services.AddSingleton<IAccountPasswordHasher, AspNetPasswordHasher>();
        services.AddSingleton<MemoryTicketStore>();

        services.AddAuthentication(scheme).AddCookie();

        services.AddOptions<CookieAuthenticationOptions>(scheme).Configure<MemoryTicketStore>(ConfigureSessionCookie);

        services.AddAuthorization();
    }

    /// <summary>Configures the authentication cookie and the server-side session store.</summary>
    private static void ConfigureSessionCookie(CookieAuthenticationOptions options, MemoryTicketStore sessions)
    {
        options.SessionStore = sessions;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = false;

        options.Cookie.Name = "__Host-TravelDbSession";
        options.Cookie.Path = "/";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;

        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };

        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    }
}