using TravelApp.API.DependencyInjection;
using TravelApp.API.ExceptionFilters;
using TravelApp.BusinessLogic.DependencyInjection;
using TravelApp.DataAccess.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options => options.Filters.Add<TravelExceptionFilter>());
builder.Services.AddOpenApi();

builder.AddTravelAppAuthentication();
builder.Services.AddBusinessLogic();
builder.Services.AddTravelDataAccess(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();