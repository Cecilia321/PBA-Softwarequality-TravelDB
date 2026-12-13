using Microsoft.Playwright;
using System.Diagnostics;
using System.Text.RegularExpressions;
using TravelApp.EndToEndTests.Setup;

namespace TravelApp.EndToEndTests.TripsTests.P24;

[Collection("EndToEnd")]
public class TripPageLoadTests : EndToEndTestBase
{
    private const int MaximumLoadTimeMs = 3000;

    // P24-T01 - NFR-04: Mine rejser indlæses på højst 3 sekunder.
    [Fact]
    public async Task MyTrips_WhenUserClicksLink_ShouldLoadWithinThreeSeconds()
    {
        // Arrange - Log ind med den seedede testbruger.
        const string userName = "anna_test";
        const string password = "TravelDemo!Anna2026";

        await Page.GotoAsync("/login");
        await Page.GetByLabel("Brugernavn").FillAsync(userName);
        await Page.GetByLabel("Adgangskode").FillAsync(password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Log ind", Exact = true }).ClickAsync();
        await Expect(Page).ToHaveURLAsync("https://localhost:4200/profile");

        ILocator link = Page.GetByRole(AriaRole.Navigation).GetByRole(AriaRole.Link, new() { Name = "Mine rejser", Exact = true });

        await Expect(link).ToBeVisibleAsync();

        // Act - Mål tiden fra klik til rejselisten er indlæst.
        Stopwatch stopwatch = Stopwatch.StartNew();

        await link.ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Næste", Exact = true })).ToBeVisibleAsync();

        stopwatch.Stop();

        // Assert - Kontrollér, at tidsgrænsen overholdes.
        Assert.True(stopwatch.Elapsed.TotalMilliseconds <= MaximumLoadTimeMs, $"Mine rejser indlæste på {stopwatch.Elapsed.TotalMilliseconds:F1} ms.");
    }

    // P24-T02 - NFR-04: Opret rejse indlæses på højst 3 sekunder.
    [Fact]
    public async Task CreateTrip_WhenUserClicksLink_ShouldLoadWithinThreeSeconds()
    {
        // Arrange - Log ind og åbn rejselisten.
        const string userName = "anna_test";
        const string password = "TravelDemo!Anna2026";

        await Page.GotoAsync("/login");
        await Page.GetByLabel("Brugernavn").FillAsync(userName);
        await Page.GetByLabel("Adgangskode").FillAsync(password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Log ind", Exact = true }).ClickAsync();
        await Expect(Page).ToHaveURLAsync("https://localhost:4200/profile");

        await Page.GetByRole(AriaRole.Navigation)
            .GetByRole(AriaRole.Link, new() { Name = "Mine rejser", Exact = true }).ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Næste", Exact = true }))
            .ToBeVisibleAsync();

        ILocator link = Page.GetByRole(AriaRole.Link, new() { Name = "+ Opret rejse", Exact = true });

        await Expect(link).ToBeVisibleAsync();

        // Act - Mål tiden fra klik til rejseformularen vises.
        Stopwatch stopwatch = Stopwatch.StartNew();

        await link.ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Opret rejse", Exact = true }))
            .ToBeVisibleAsync();

        stopwatch.Stop();

        // Assert - Kontrollér, at tidsgrænsen overholdes.
        Assert.True(stopwatch.Elapsed.TotalMilliseconds <= MaximumLoadTimeMs,
            $"Opret rejse indlæste på {stopwatch.Elapsed.TotalMilliseconds:F1} ms.");
    }

    // P24-T03 - NFR-04: Rejsedetaljer indlæses på højst 3 sekunder.
    [Fact]
    public async Task TripDetails_WhenUserClicksLink_ShouldLoadWithinThreeSeconds()
    {
        // Arrange - Log ind og åbn rejselisten.
        const string userName = "anna_test";
        const string password = "TravelDemo!Anna2026";
        const string planNotes = "Book hotel and plan sightseeing.";

        await Page.GotoAsync("/login");
        await Page.GetByLabel("Brugernavn").FillAsync(userName);
        await Page.GetByLabel("Adgangskode").FillAsync(password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Log ind", Exact = true }).ClickAsync();
        await Expect(Page).ToHaveURLAsync("https://localhost:4200/profile");

        await Page.GetByRole(AriaRole.Navigation)
            .GetByRole(AriaRole.Link, new() { Name = "Mine rejser", Exact = true }).ClickAsync();

        // Find en bestemt eksisterende rejse fra Seed Data.
        ILocator link = Page.Locator("article")
            .Filter(new() { HasText = planNotes })
            .GetByRole(AriaRole.Link, new() { Name = "Se rejse", Exact = true });

        await Expect(link).ToBeVisibleAsync();

        // Act - Mål tiden fra klik til rejsens detaljer vises.
        Stopwatch stopwatch = Stopwatch.StartNew();

        await link.ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Rejsedetaljer", Exact = true }))
            .ToBeVisibleAsync();

        stopwatch.Stop();

        // Assert - Kontrollér, at tidsgrænsen overholdes.
        Assert.True(stopwatch.Elapsed.TotalMilliseconds <= MaximumLoadTimeMs,
            $"Rejsedetaljer indlæste på {stopwatch.Elapsed.TotalMilliseconds:F1} ms.");
    }

    // P24-T04 - NFR-04: Min rejsehistorik indlæses på højst 3 sekunder.
    [Fact]
    public async Task TripHistory_WhenUserClicksLink_ShouldLoadWithinThreeSeconds()
    {
        // Arrange - Log ind med den seedede testbruger.
        const string userName = "anna_test";
        const string password = "TravelDemo!Anna2026";

        await Page.GotoAsync("/login");
        await Page.GetByLabel("Brugernavn").FillAsync(userName);
        await Page.GetByLabel("Adgangskode").FillAsync(password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Log ind", Exact = true }).ClickAsync();
        await Expect(Page).ToHaveURLAsync("https://localhost:4200/profile");

        ILocator link = Page.GetByRole(AriaRole.Navigation)
            .GetByRole(AriaRole.Link, new() { Name = "Rejsehistorik", Exact = true });

        await Expect(link).ToBeVisibleAsync();

        // Act - Mål tiden fra klik til rejsehistorikkens data vises.
        Stopwatch stopwatch = Stopwatch.StartNew();

        await link.ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Min rejsehistorik", Exact = true }))
            .ToBeVisibleAsync();

        // Vent på, at alle tre statistikker viser tal frem for placeholders.
        await Expect(Page.Locator(".stat-card h2:visible")
            .Filter(new() { HasTextRegex = new Regex(@"^\s*\d+\s*$") }))
            .ToHaveCountAsync(3);

        stopwatch.Stop();

        // Assert - Kontrollér, at tidsgrænsen overholdes.
        Assert.True(stopwatch.Elapsed.TotalMilliseconds <= MaximumLoadTimeMs,
            $"Min rejsehistorik indlæste på {stopwatch.Elapsed.TotalMilliseconds:F1} ms.");
    }
}