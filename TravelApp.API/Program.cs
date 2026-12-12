using Scalar.AspNetCore;
using System.Text.Json.Serialization;
using TravelApp.API.Auth;
using TravelApp.API.DependencyInjection;
using TravelApp.API.Development;
using TravelApp.API.ExceptionFilters;
using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DependencyInjection;
using TravelApp.DataAccess.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers(options =>
    options.Filters.Add<TravelExceptionFilter>())
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict;
    });

// JSON configuration for OpenAPI
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.NumberHandling =
        JsonNumberHandling.Strict;
});
builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0;
});

// -- Add API Services (Authentication and Authorization)
builder.AddTravelAppAuthentication();

// -- Add Business Logic Services
builder.Services.AddBusinessLogic();

// -- Add Data Access Services
builder.Services.AddDataAccess(builder.Configuration);

var app = builder.Build();


// OpenAPI and Scalar (Development only)
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Automatic Postman collection synchronization
app.UsePostmanSynchronization();

await app.RunAsync();