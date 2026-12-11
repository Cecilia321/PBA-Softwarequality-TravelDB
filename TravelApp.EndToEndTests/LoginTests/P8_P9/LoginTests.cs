using Microsoft.Playwright;
using Microsoft.Playwright.Xunit.v3;

namespace TravelApp.EndToEndTests.LoginTests.P8_P9;

/// <summary>End-to-end-tests for login og logout gennem TravelApps brugergrænseflade.</summary>
public class LoginTests : PageTest
{
    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
            BaseURL = "https://localhost:4200",
            // Acceptér det lokale udviklingscertifikat i testbrowseren.
            IgnoreHTTPSErrors = true
        };
    }

    // P8-T01: Et vellykket login viser den rigtige brugers profil.
    [Fact]
    public async Task Login_WhenCredentialsAreValid_ShouldShowTheUsersProfile()
    {
        // Arrange - Åbn loginformularen med oplysningerne til den seedede testkonto.
        const string userName = "anna.test";
        const string password = "TravelDemo!Anna2026";
        const string expectedFullName = "Anna Jensen";

        await Page.GotoAsync("/login");

        // Act - Udfyld og indsend loginformularen.
        await Page.Locator("#username").FillAsync(userName);
        await Page.Locator("#password").FillAsync(password);
        await Page.Locator("button[type='submit']").ClickAsync();

        // Assert - Kontrollér, at brugerens fulde navn vises som en overskrift.
        var profileName = Page.GetByRole(AriaRole.Heading, new()
        {
            Name = expectedFullName,
            Exact = true
        });

        await Expect(profileName).ToBeVisibleAsync();
    }

    // Et vellykket logout gør linket Log ind synligt igen i navigationen.
    [Fact]
    public async Task Logout_WhenUserIsSignedIn_ShouldShowLoginLink()
    {
        // Arrange - Log ind, så testen har sin egen session.
        const string userName = "anna.test";
        const string password = "TravelDemo!Anna2026";

        await Page.GotoAsync("/login");
        await Page.Locator("#username").FillAsync(userName);
        await Page.Locator("#password").FillAsync(password);
        await Page.Locator("button[type='submit']").ClickAsync();

        var navigation = Page.Locator("#main-navigation");

        // Act - Klik på Log ud i navigationen.
        await navigation.GetByRole(AriaRole.Button, new()
        {
            Name = "Log ud",
            Exact = true
        }).ClickAsync();

        // Assert - Kontrollér, at navigationen nu viser linket Log ind.
        var loginLink = navigation.GetByRole(AriaRole.Link, new()
        {
            Name = "Log ind",
            Exact = true
        });

        await Expect(loginLink).ToBeVisibleAsync();
    }
}