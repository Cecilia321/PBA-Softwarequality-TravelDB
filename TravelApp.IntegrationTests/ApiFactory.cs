using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using TravelApp.BusinessLogic.DTOs.ExternalLocations;
using TravelApp.BusinessLogic.Interfaces;
using TravelDb.Setup.Services;

namespace TravelApp.IntegrationTests;

/// <summary>Starts the real API against the test database, with only the external locations client faked.</summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    public const int CopenhagenId = 2618425;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        // AddDataAccess reads these while the app is being built, so they are passed as settings
        builder.UseSetting("ConnectionStrings:TravelDb", TestDatabaseService.ConnectionString);
        builder.UseSetting("ExternalApi:CountriesDev", "https://localhost/");
        builder.UseSetting("Postman:Enabled", "false");

        builder.ConfigureTestServices(services =>
        {
            Mock<IExternalLocationsClient> locations = new Mock<IExternalLocationsClient>();
            locations
                .Setup(client => client.GetCityByIdAsync(CopenhagenId))
                .ReturnsAsync(new ExternalCityDTO
                {
                    ExternalCityId = CopenhagenId,
                    Name = "Copenhagen",
                    CountryCode = "DK"
                });
            locations
                .Setup(client => client.GetCountryByCodeAsync("DK"))
                .ReturnsAsync(new ExternalCountryDTO
                {
                    Alpha2Code = "DK",
                    Name = "Denmark",
                    Region = "Europe",
                    Subregion = "Northern Europe"
                });

            // Replace the real countries.dev client
            services.RemoveAll<IExternalLocationsClient>();
            services.AddSingleton(locations.Object);
        });
    }
}