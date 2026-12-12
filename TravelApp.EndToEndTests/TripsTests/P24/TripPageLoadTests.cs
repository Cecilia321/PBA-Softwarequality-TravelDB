using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit.v3;
using Xunit;

namespace TravelApp.EndToEndTests.TripsTests.P24;
/// <summary>
/// P24-T01
/// P24-T02
/// P24-T03
/// P24-T04
/// </summary>
public class TripPageLoadTests : PageTest
{
    private const int MaximumLoadTimeMs = 3000;

    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
            BaseURL = "https://localhost:4200",
            IgnoreHTTPSErrors = true
        };
    }

    // Test case: P24-T01–P24-T04
    // Test level: End-to-End Performance Test
    // Why: Vi måler fra klik på linket, til sidens indhold er synligt,
    // og kontrollerer, at hver side indlæses på højst 3000 ms under normale forhold.
    [Theory]
    [InlineData("Mine rejser")]        // P24-T01
    [InlineData("Opret rejse")]        // P24-T02
    [InlineData("Rejsedetaljer")]      // P24-T03
    [InlineData("Min rejsehistorik")]  // P24-T04
    public async Task Page_WhenUserClicksLink_ShouldLoadWithinThreeSeconds(string pageName)
    {
        // Arrange
        const string userName = "anna.test";
        const string password = "TravelDemo!Anna2026";

        await Page.GotoAsync("/login");
        await Page.Locator("#username").FillAsync(userName);
        await Page.Locator("#password").FillAsync(password);
        await Page.Locator("button[type='submit']").ClickAsync();
        await Page.WaitForURLAsync("**/profile");

        ILocator myTripsLink = Page.GetByRole(AriaRole.Link, new()
        {
            Name = "Mine rejser",
            Exact = true
        });

        if (pageName is "Opret rejse" or "Rejsedetaljer")
        {
            await myTripsLink.ClickAsync();
        }

        (ILocator Link, ILocator[] ReadyElements) navigation = pageName switch
        {
            "Mine rejser" => (
                myTripsLink,
                [
                    Page.Locator("app-trip-card")
                        .Or(Page.GetByText("Der er ingen rejser at vise.", new() { Exact = true }))
                        .First
                ]),

            "Opret rejse" => (
                Page.GetByRole(AriaRole.Link, new() { Name = "+ Opret rejse", Exact = true }),
                [
                    Page.GetByRole(AriaRole.Heading, new() { Name = "Opret en ny rejse", Exact = true }),
                    Page.GetByRole(AriaRole.Button, new() { Name = "Opret rejse", Exact = true })
                ]),

            "Rejsedetaljer" => (
                Page.GetByRole(AriaRole.Link, new() { Name = "Se rejse", Exact = true }).First,
                [
                    Page.GetByRole(AriaRole.Heading, new() { Name = "Rejsedetaljer", Exact = true })
                ]),

            "Min rejsehistorik" => (
                Page.Locator("nav a[href='/history']"),
                [
                    Page.GetByRole(AriaRole.Heading, new()
                    {
                        Name = "Min rejsehistorik",
                        Exact = true
                    }),
                Page.Locator(".stat-card")
                    .Filter(new() { HasText = "Afsluttede rejser" })
                    .Locator("h2")
                    .Filter(new() { HasTextRegex = new Regex(@"^\s*\d+\s*$") }),
                Page.Locator(".stat-card")
                    .Filter(new() { HasText = "Besøgte lande" })
                    .Locator("h2")
                    .Filter(new() { HasTextRegex = new Regex(@"^\s*\d+\s*$") }),
                Page.Locator(".stat-card")
                    .Filter(new() { HasText = "Besøgte byer" })
                    .Locator("h2")
                    .Filter(new() { HasTextRegex = new Regex(@"^\s*\d+\s*$") })
            ]),

            _ => throw new ArgumentOutOfRangeException(nameof(pageName), pageName, "Ukendt side.")
        };

        var (link, readyElements) = navigation;
        await link.WaitForAsync(new() { State = WaitForSelectorState.Visible });

        // Act
        Stopwatch stopwatch = Stopwatch.StartNew();

        await link.ClickAsync();
        await Task.WhenAll(readyElements.Select(element => element.WaitForAsync(new() { State = WaitForSelectorState.Visible })));

        stopwatch.Stop();
        double loadTimeMs = stopwatch.Elapsed.TotalMilliseconds;

        // Assert
        Assert.True(loadTimeMs <= MaximumLoadTimeMs, $"{pageName} indlæste på {loadTimeMs:F1} ms. Grænsen er {MaximumLoadTimeMs} ms.");
    }
}