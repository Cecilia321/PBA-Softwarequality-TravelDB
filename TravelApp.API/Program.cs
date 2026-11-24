using Microsoft.AspNetCore.Mvc;
using TravelApp.API.DependencyInjection;
using TravelApp.API.ExceptionFilters;
using TravelApp.BusinessLogic.DependencyInjection;
using TravelApp.DataAccess.DependencyInjection;
using Scalar.AspNetCore;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DependencyInjection;
using TravelApp.DataAccess.DependencyInjection;
using TravelApp.BusinessLogic.Interfaces;

using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<TravelExceptionFilter>();
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});
// Add services to the container.
builder.Services.AddHttpClient<IExternalLocationsClient, CountriesDevClient>(
    client =>
    {
        client.BaseAddress = new Uri("https://countries.dev/");
        client.Timeout = TimeSpan.FromSeconds(10);
    });

builder.Services.AddOpenApi();

// Register application services.
builder.AddTravelAppAuthentication();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

// -- Add Business Logic Services
builder.Services.AddBusinessLogic();

// -- Add Data Access Services
builder.Services.AddDataAccess(builder.Configuration);

var app = builder.Build();


app.UseHttpsRedirection();
app.UseRouting();

// OpenAPI and Scalar (Development only)

if (app.Environment.IsDevelopment())
{
    // Serve Scalar's custom JavaScript configuration.
    //app.UseStaticFiles();

    // Generate and expose OpenAPI documentation.
    app.MapOpenApi();

    // Configure Scalar with automatic JWT handling.
    app.MapScalarApiReference(options =>
    {
        //options.WithJavaScriptConfiguration("/scalar/config.js");
    });
}

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();