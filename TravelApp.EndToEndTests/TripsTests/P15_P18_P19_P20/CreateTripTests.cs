using Microsoft.Playwright;
using Microsoft.Playwright.Xunit.v3;

namespace TravelApp.EndToEndTests.TripsTests.P15_P18_P19_P20;

/// <summary>End-to-end-test for at oprette en rejse gennem brugergrænsefladen.</summary>
public class CreateTripTests : PageTest
{
    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
            BaseURL = "https://localhost:4200",
            IgnoreHTTPSErrors = true
        };
    }

    // En ny planlagt rejse skal stadig vises under Mine rejser efter genindlæsning.
    [Fact]
    public async Task CreateTrip_WhenUserSubmitsValidTrip_ShouldShowSavedTripAfterReload()
    {
        // Arrange - Log ind med den lokale testkonto, og åbn rejseformularen.
        const string userName = "anna.test";
        const string password = "TravelDemo!Anna2026";
        string planNotes = $"Playwright-testrejse {Guid.NewGuid():N}";
        DateTime startDate = DateTime.UtcNow.Date.AddDays(30);
        DateTime endDate = startDate.AddDays(3);

        await Page.GotoAsync("/login");
        await Page.Locator("#username").FillAsync(userName);
        await Page.Locator("#password").FillAsync(password);
        await Page.Locator("button[type='submit']").ClickAsync();
        await Page.WaitForURLAsync("**/profile");

        await Page.GetByRole(AriaRole.Link, new()
        {
            Name = "Mine rejser", 
            Exact = true
        }).ClickAsync();

        await Page.GetByRole(AriaRole.Link, new()
        {
            Name = "+ Opret rejse", 
            Exact = true
        }).ClickAsync();

        // Act - Udfyld formularen, gem rejsen, og genindlæs rejselisten.
        await Page.Locator("#startDate").FillAsync(startDate.ToString("yyyy-MM-dd"));
        await Page.Locator("#endDate").FillAsync(endDate.ToString("yyyy-MM-dd"));
        await Page.Locator("#planNotes").FillAsync(planNotes);

        await Page.GetByRole(AriaRole.Button, new()
        {
            Name = "Opret rejse", 
            Exact = true
        }).ClickAsync();

        await Page.WaitForURLAsync("**/trips");
        await Page.ReloadAsync();

        // Assert - Kontrollér, at rejsens unikke note vises igen efter genindlæsning.
        await Expect(Page.GetByText(planNotes, new() { Exact = true })).ToBeVisibleAsync();
    }

    // En ændret planlægningsnote skal stadig være gemt efter genindlæsning.
    [Fact]
    public async Task EditTrip_WhenPlanNotesAreChanged_ShouldShowSavedNotesAfterReload()
    {
        // Arrange - Log ind med den lokale testkonto.
        const string userName = "anna.test";
        const string password = "TravelDemo!Anna2026";
        string originalNotes = $"Playwright-testrejse {Guid.NewGuid():N}";
        const string updatedNotes = "Opdateret rejseplan fra Playwright";
        DateTime startDate = DateTime.UtcNow.Date.AddDays(30);
        DateTime endDate = startDate.AddDays(3);

        await Page.GotoAsync("/login");
        await Page.Locator("#username").FillAsync(userName);
        await Page.Locator("#password").FillAsync(password);
        await Page.Locator("button[type='submit']").ClickAsync();
        await Page.WaitForURLAsync("**/profile");

        // Opret en planlagt rejse med en unik note, så vi kan finde dens rejsekort.
        await Page.GetByRole(AriaRole.Link, new() { Name = "Mine rejser", Exact = true }).ClickAsync();
        await Page.GetByRole(AriaRole.Link, new() { Name = "+ Opret rejse", Exact = true }).ClickAsync();

        await Page.Locator("#startDate").FillAsync(startDate.ToString("yyyy-MM-dd"));
        await Page.Locator("#endDate").FillAsync(endDate.ToString("yyyy-MM-dd"));
        await Page.Locator("#planNotes").FillAsync(originalNotes);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Opret rejse", Exact = true }).ClickAsync();

        await Page.WaitForURLAsync("**/trips");

        var tripCard = Page.Locator("article").Filter(new()
        {
            Has = Page.GetByText(originalNotes, new() { Exact = true })
        });

        await tripCard.GetByRole(AriaRole.Link, new() { Name = "Se rejse", Exact = true }).ClickAsync();

        // Act - Gem den nye note, og vent på kvitteringen, før siden genindlæses.
        var planNotesField = Page.Locator("#editPlanNotes");
        await planNotesField.FillAsync(updatedNotes);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Gem ændringer", Exact = true }).ClickAsync();

        await Page.GetByText("Rejsen er blevet opdateret.", new() { Exact = true }).WaitForAsync();

        await Page.ReloadAsync();

        // Assert - Kontrollér, at den gemte note står i feltet efter genindlæsning.
        await Expect(planNotesField).ToHaveValueAsync(updatedNotes);
    }

    // En slettet rejse skal være væk fra Mine rejser, når listen er indlæst.
    [Fact]
    public async Task DeleteTrip_WhenUserConfirmsDeletion_ShouldRemoveTripFromList()
    {
        // Arrange - Log ind med den lokale testkonto.
        const string userName = "anna.test";
        const string password = "TravelDemo!Anna2026";
        string planNotes = $"Playwright-slettetest {Guid.NewGuid():N}";
        DateTime startDate = DateTime.UtcNow.Date.AddDays(30);
        DateTime endDate = startDate.AddDays(3);

        await Page.GotoAsync("/login");
        await Page.Locator("#username").FillAsync(userName);
        await Page.Locator("#password").FillAsync(password);
        await Page.Locator("button[type='submit']").ClickAsync();
        await Page.WaitForURLAsync("**/profile");

        // Opret testens egen rejse, og åbn den via dens unikke note.
        await Page.GetByRole(AriaRole.Link, new() { Name = "Mine rejser", Exact = true }).ClickAsync();
        await Page.GetByRole(AriaRole.Link, new() { Name = "+ Opret rejse", Exact = true }).ClickAsync();

        await Page.Locator("#startDate").FillAsync(startDate.ToString("yyyy-MM-dd"));
        await Page.Locator("#endDate").FillAsync(endDate.ToString("yyyy-MM-dd"));
        await Page.Locator("#planNotes").FillAsync(planNotes);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Opret rejse", Exact = true }).ClickAsync();
        await Page.WaitForURLAsync("**/trips");

        var tripCard = Page.Locator("article").Filter(new()
        {
            Has = Page.GetByText(planNotes, new() { Exact = true })
        });

        await tripCard.GetByRole(AriaRole.Link, new() { Name = "Se rejse", Exact = true }).ClickAsync();

        // Act - Acceptér browserens bekræftelse, når der klikkes på Slet rejse.
        Page.Dialog += async (_, dialog) => await dialog.AcceptAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Slet rejse", Exact = true }).ClickAsync();
        await Page.WaitForURLAsync("**/trips");

        // Vent på en indlæst liste, så testen ikke består, mens siden stadig henter rejser.
        var tripListLoaded = Page.Locator("app-trip-card").Or(Page.GetByText("Der er ingen rejser at vise.", new() { Exact = true }));

        await tripListLoaded.First.WaitForAsync();

        // Assert - Kontrollér, at den slettede rejse ikke længere er i listen.
        await Expect(tripCard).ToHaveCountAsync(0);
    }

    // En afsluttet rejse skal vises i rejsehistorikken med destination og oplevelsesnote.
    [Fact]
    public async Task CompleteTrip_WhenUserSavesCompletedStatus_ShouldShowTripInHistory()
    {
        // Arrange - Log ind med den lokale testkonto.
        const string userName = "anna.test";
        const string password = "TravelDemo!Anna2026";
        string planNotes = $"Playwright-historiktest {Guid.NewGuid():N}";
        string experienceNotes = $"Afsluttet rejse til København {Guid.NewGuid():N}";
        DateTime startDate = DateTime.UtcNow.Date.AddDays(30);
        DateTime endDate = startDate.AddDays(3);

        await Page.GotoAsync("/login");
        await Page.Locator("#username").FillAsync(userName);
        await Page.Locator("#password").FillAsync(password);
        await Page.Locator("button[type='submit']").ClickAsync();
        await Page.WaitForURLAsync("**/profile");

        await Page.GetByRole(AriaRole.Link, new() { Name = "Mine rejser", Exact = true }).ClickAsync();
        await Page.GetByRole(AriaRole.Link, new() { Name = "+ Opret rejse", Exact = true }).ClickAsync();

        // Opret testens egen planlagte rejse, og vælg København i bysøgeren.
        await Page.Locator("#startDate").FillAsync(startDate.ToString("yyyy-MM-dd"));
        await Page.Locator("#endDate").FillAsync(endDate.ToString("yyyy-MM-dd"));
        await Page.Locator("#planNotes").FillAsync(planNotes);

        var citySearch = Page.Locator("app-external-city-search");
        await citySearch.Locator("#create-trip-city").FillAsync("Copenhagen");
        await citySearch.Locator("#create-trip-country").FillAsync("DK");
        await citySearch.GetByRole(AriaRole.Button, new() { Name = "Søg", Exact = true }).ClickAsync();

        var copenhagenResult = citySearch.Locator(".list-group-item").Filter(new()
        {
            Has = Page.GetByText("Copenhagen – DK", new() { Exact = true })
        });

        await copenhagenResult.GetByRole(AriaRole.Button, new()
        {
            Name = "+ Tilføj",
            Exact = true
        }).ClickAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Opret rejse", Exact = true }).ClickAsync();
        await Page.WaitForURLAsync("**/trips");

        var plannedTrip = Page.Locator("article").Filter(new()
        {
            Has = Page.GetByText(planNotes, new() { Exact = true })
        });

        await plannedTrip.GetByRole(AriaRole.Link, new() { Name = "Se rejse", Exact = true }).ClickAsync();

        // Act - Markér rejsen som afsluttet, gem oplevelsesnoten, og åbn historikken.
        await Page.Locator("#experienceNotes").FillAsync(experienceNotes);
        await Page.Locator("#tripStatus").SelectOptionAsync("Completed");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Gem ændringer", Exact = true }).ClickAsync();

        await Page.GetByText("Rejsen er blevet opdateret.", new() { Exact = true }).WaitForAsync();

        await Page.GetByRole(AriaRole.Link, new() { Name = "Rejsehistorik", Exact = true }).ClickAsync();

        // Assert - Kontrollér destinationen på rejsekortet med testens unikke oplevelsesnote.
        var completedTrip = Page.Locator("article").Filter(new()
        {
            Has = Page.GetByText(experienceNotes, new() { Exact = true })
        });

        await Expect(completedTrip.GetByRole(AriaRole.Heading, new()
        {
            Name = "Copenhagen, Denmark",
            Exact = true
        })).ToBeVisibleAsync();
    }
}