using Scalar.AspNetCore;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DependencyInjection;
using TravelApp.DataAccess.DependencyInjection;

using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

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

app.UseAuthorization();

app.MapControllers();

app.Run();