using Microsoft.AspNetCore.Mvc;
using TravelApp.API.DependencyInjection;
using TravelApp.API.ExceptionFilters;
using TravelApp.BusinessLogic.DependencyInjection;
using TravelApp.DataAccess.DependencyInjection;
using Scalar.AspNetCore;
using TravelApp.API.Auth;
using TravelApp.BusinessLogic.Auth;
using TravelApp.API.Development;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<TravelExceptionFilter>();
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});
// Add services to the container.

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
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Automatic Postman collection synchronization
app.UsePostmanSynchronization();

app.Run();