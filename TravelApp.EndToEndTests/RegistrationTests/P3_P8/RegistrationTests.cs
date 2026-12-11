using Microsoft.Playwright;
using Microsoft.Playwright.Xunit.v3;

namespace TravelApp.EndToEndTests.RegistrationTests.P3_P8;

/// <summary>End-to-end-test for registrering og login som ny bruger.</summary>
public class RegistrationTests : PageTest
{
    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
            BaseURL = "https://localhost:4200",
            IgnoreHTTPSErrors = true
        };
    }

    // En ny bruger vælger en hjemby, opretter sin konto og ser sin profil efter login.
    [Fact]
    public async Task Register_WhenNewUserSignsIn_ShouldShowTheCreatedProfile()
    {
        // Arrange - Brug et nyt brugernavn ved hver kørsel.
        const string firstName = "Playwright";
        const string lastName = "Testbruger";
        const string password = "TravelTest42!";
        string userName = $"e2e_{Guid.NewGuid():N}"[..20];
        string expectedFullName = $"{firstName} {lastName}";

        await Page.GotoAsync("/register");

        // Act - Udfyld registreringsformularen og vælg København som hjemby.
        await Page.Locator("#firstName").FillAsync(firstName);
        await Page.Locator("#lastName").FillAsync(lastName);
        await Page.Locator("#birthday").FillAsync("2000-05-15");
        await Page.Locator("#homeCity").FillAsync("Copenhagen");
        await Page.Locator("#homeCountryCode").FillAsync("DK");

        var citySearch = Page.Locator("app-external-city-search");
        await citySearch.GetByRole(AriaRole.Button, new()
        {
            Name = "Søg",
            Exact = true
        }).ClickAsync();

        var copenhagenResult = citySearch.Locator(".list-group-item").Filter(new()
        {
            Has = Page.GetByText("Copenhagen – DK", new() { Exact = true })
        });

        await copenhagenResult.GetByRole(AriaRole.Button).ClickAsync();

        await Page.Locator("#registerUsername").FillAsync(userName);
        await Page.Locator("#registerPassword").FillAsync(password);
        await Page.GetByRole(AriaRole.Button, new()
        {
            Name = "Opret profil",
            Exact = true
        }).ClickAsync();

        // Log ind gennem formularen med den konto, testen lige har oprettet.
        await Page.WaitForURLAsync("**/login");
        await Page.Locator("#username").FillAsync(userName);
        await Page.Locator("#password").FillAsync(password);
        await Page.Locator("button[type='submit']").ClickAsync();

        // Assert - Kontrollér, at den nye brugers fulde navn vises på profilen.
        var profileName = Page.GetByRole(AriaRole.Heading, new()
        {
            Name = expectedFullName,
            Exact = true
        });

        await Expect(profileName).ToBeVisibleAsync();
    }
}