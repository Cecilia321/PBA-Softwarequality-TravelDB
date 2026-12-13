using Microsoft.Playwright;
using TravelApp.EndToEndTests.Setup;

namespace TravelApp.EndToEndTests.TripsTests.P15_P18_P19_P20;

[Collection("EndToEnd")]
public class CreateTripTests : EndToEndTestBase
{
    // P18-T02 - FR-13, FR-16, FR-17, FR-18.
    // Oprettelse af en gyldig rejse uden destinationer.
    [Fact]
    public async Task CreateTrip_WhenUserSubmitsValidTrip_ShouldShowSavedTripAfterReload()
    {
        // Arrange - Klargør testdata og log ind.
        const string userName = "anna.test";
        const string password = "TravelDemo!Anna2026";
        const string planNotes = "Planlagt testrejse";

        DateTime startDate = DateTime.UtcNow.Date.AddDays(30);
        DateTime endDate = startDate.AddDays(3);

        await Page.GotoAsync("/login");
        await Page.GetByLabel("Brugernavn").FillAsync(userName);
        await Page.GetByLabel("Adgangskode").FillAsync(password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Log ind", Exact = true }).ClickAsync();
        await Expect(Page).ToHaveURLAsync("https://localhost:4200/profile");

        await Page.GotoAsync("/trips/create");

        // Act - Udfyld rejseformularen og opret rejsen.
        await Page.GetByLabel("Startdato").FillAsync(startDate.ToString("yyyy-MM-dd"));
        await Page.GetByLabel("Slutdato").FillAsync(endDate.ToString("yyyy-MM-dd"));
        await Page.GetByLabel("Planlægningsnoter").FillAsync(planNotes);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Opret rejse", Exact = true }).ClickAsync();

        await Expect(Page).ToHaveURLAsync("https://localhost:4200/trips");
        await Page.ReloadAsync();

        // Assert - Kontrollér, at rejsen er gemt med de korrekte oplysninger.
        ILocator tripCard = Page.Locator("article").Filter(new()
        {
            HasText = planNotes
        });

        await Expect(tripCard).ToBeVisibleAsync();
        await Expect(tripCard).ToContainTextAsync("Planlagt");
        await Expect(tripCard).ToContainTextAsync($"{startDate:dd'/'MM'/'yyyy} – {endDate:dd'/'MM'/'yyyy}");
    }

    // P19-T01 - FR-19: Redigering af en eksisterende rejse.
    [Fact]
    public async Task EditTrip_WhenPlanNotesAreChanged_ShouldShowSavedNotesAfterReload()
    {
        // Arrange - Log ind og opret testens egen rejse.
        const string userName = "anna.test";
        const string password = "TravelDemo!Anna2026";
        const string originalNotes = "Oprindelig rejseplan";
        const string updatedNotes = "Opdateret rejseplan";

        await Page.GotoAsync("/login");
        await Page.GetByLabel("Brugernavn").FillAsync(userName);
        await Page.GetByLabel("Adgangskode").FillAsync(password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Log ind", Exact = true }).ClickAsync();
        await Expect(Page).ToHaveURLAsync("https://localhost:4200/profile");

        await Page.GotoAsync("/trips/create");
        await Page.GetByLabel("Planlægningsnoter").FillAsync(originalNotes);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Opret rejse", Exact = true }).ClickAsync();

        // Find og åbn den oprettede rejse.
        ILocator tripCard = Page.Locator("article").Filter(new()
        {
            HasText = originalNotes
        });

        await tripCard.GetByRole(AriaRole.Link, new() { Name = "Se rejse" }).ClickAsync();

        // Act - Rediger planlægningsnoten og gem ændringen.
        await Page.GetByLabel("Planlægningsnoter").FillAsync(updatedNotes);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Gem ændringer" }).ClickAsync();

        await Expect(Page.GetByText("Rejsen er blevet opdateret.")).ToBeVisibleAsync();
        await Page.ReloadAsync();

        // Assert - Kontrollér, at den ændrede note stadig er gemt.
        await Expect(Page.GetByLabel("Planlægningsnoter")).ToHaveValueAsync(updatedNotes);
    }

    // P20-T01 - FR-20: Sletning af brugerens egen rejse.
    [Fact]
    public async Task DeleteTrip_WhenUserConfirmsDeletion_ShouldRemoveTripFromList()
    {
        // Arrange - Log ind og opret en rejse, der skal slettes.
        const string userName = "anna.test";
        const string password = "TravelDemo!Anna2026";
        const string planNotes = "Rejse til sletning";

        await Page.GotoAsync("/login");
        await Page.GetByLabel("Brugernavn").FillAsync(userName);
        await Page.GetByLabel("Adgangskode").FillAsync(password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Log ind", Exact = true }).ClickAsync();
        await Expect(Page).ToHaveURLAsync("https://localhost:4200/profile");

        await Page.GotoAsync("/trips/create");
        await Page.GetByLabel("Planlægningsnoter").FillAsync(planNotes);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Opret rejse", Exact = true }).ClickAsync();

        ILocator tripCard = Page.Locator("article").Filter(new()
        {
            HasText = planNotes
        });

        await Expect(tripCard).ToBeVisibleAsync();
        await tripCard.GetByRole(AriaRole.Link, new() { Name = "Se rejse" }).ClickAsync();

        // Act - Slet rejsen og acceptér browserens bekræftelsesdialog.
        Page.Dialog += async (_, dialog) => await dialog.AcceptAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Slet rejse" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync("https://localhost:4200/trips");
        await Page.ReloadAsync();

        // Vent på, at rejselisten er indlæst, inden sletningen kontrolleres.
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Næste", Exact = true })).ToBeVisibleAsync();

        // Assert - Kontrollér, at rejsen ikke længere findes på listen.
        await Expect(tripCard).ToHaveCountAsync(0);
    }

    // Relateret til P15-T02 - FR-09, FR-14.
    // En afsluttet rejse skal vises i rejsehistorikken.
    [Fact]
    public async Task CompleteTrip_WhenUserSavesCompletedStatus_ShouldShowTripInHistory()
    {
        // Arrange - Log ind og åbn rejseformularen.
        const string userName = "anna.test";
        const string password = "TravelDemo!Anna2026";
        const string planNotes = "Rejse til København";
        const string experienceNotes = "En god rejse til København";

        await Page.GotoAsync("/login");
        await Page.GetByLabel("Brugernavn").FillAsync(userName);
        await Page.GetByLabel("Adgangskode").FillAsync(password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Log ind", Exact = true }).ClickAsync();
        await Expect(Page).ToHaveURLAsync("https://localhost:4200/profile");

        await Page.GotoAsync("/trips/create");
        await Page.GetByLabel("Planlægningsnoter").FillAsync(planNotes);

        // Søg efter København gennem den eksterne API.
        await Page.GetByLabel("Bynavn").FillAsync("Copenhagen");
        await Page.GetByLabel("Landekode").FillAsync("DK");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Søg", Exact = true }).ClickAsync();

        ILocator cityResult = Page.Locator(".list-group-item").Filter(new()
        {
            Has = Page.GetByText("Copenhagen – DK", new() { Exact = true })
        });

        await cityResult.GetByRole(AriaRole.Button, new() { Name = "+ Tilføj" }).ClickAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Opret rejse", Exact = true }).ClickAsync();

        // Find og åbn den oprettede rejse.
        ILocator tripCard = Page.Locator("article").Filter(new()
        {
            HasText = planNotes
        });

        await tripCard.GetByRole(AriaRole.Link, new() { Name = "Se rejse" }).ClickAsync();

        // Act - Tilføj oplevelsesnoten og markér rejsen som afsluttet.
        await Page.GetByLabel("Oplevelsesnoter").FillAsync(experienceNotes);
        await Page.GetByLabel("Status").SelectOptionAsync("Completed");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Gem ændringer" }).ClickAsync();

        await Expect(Page.GetByText("Rejsen er blevet opdateret.")).ToBeVisibleAsync();
        await Page.GotoAsync("/history");

        // Assert - Kontrollér, at rejsen findes i historikken.
        ILocator completedTrip = Page.Locator("article").Filter(new()
        {
            HasText = experienceNotes
        });

        await Expect(completedTrip).ToBeVisibleAsync();
        await Expect(completedTrip).ToContainTextAsync("Copenhagen, Denmark");
    }
}