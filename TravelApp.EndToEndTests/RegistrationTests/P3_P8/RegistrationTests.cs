using Microsoft.Playwright;
using TravelApp.EndToEndTests.Setup;

namespace TravelApp.EndToEndTests.RegistrationTests.P3_P8;

// P3-T01 - FR-01, FR-07: Oprettelse af bruger med gyldige oplysninger.
// P8-T01 - FR-02: Login med gyldige legitimationsoplysninger.
// End-to-End UI Testing - Happy Path.

[Collection("EndToEnd")]
public class RegistrationTests : EndToEndTestBase
{
    [Fact]
    public async Task Register_WhenNewUserSignsIn_ShouldShowTheCreatedProfile()
    {
        // Arrange - Klargør gyldige registreringsoplysninger.
        const string firstName = "Playwright";
        const string lastName = "Testbruger";
        const string password = "TravelTest42!";
        const string birthday = "2000-05-15";
        const string homeCity = "Copenhagen";
        const string countryCode = "DK";

        // Genererer et unikt brugernavn til den nye bruger.
        string userName = $"e2e_{Guid.NewGuid():N}"[..20];
        string expectedFullName = $"{firstName} {lastName}";

        await Page.GotoAsync("/register");

        // Act - Udfyld brugerens personlige oplysninger.
        await Page.GetByLabel("Fornavn").FillAsync(firstName);
        await Page.GetByLabel("Efternavn").FillAsync(lastName);
        await Page.GetByLabel("Fødselsdato").FillAsync(birthday);

        // Søg efter hjembyen gennem den eksterne API.
        await Page.GetByLabel("Bynavn").FillAsync(homeCity);
        await Page.GetByLabel("Landekode").FillAsync(countryCode);

        await Page.GetByRole(AriaRole.Button, new()
        {
            Name = "Søg",
            Exact = true
        }).ClickAsync();

        // Find det korrekte søgeresultat for København i Danmark.
        ILocator cityResult = Page.Locator(".list-group-item").Filter(new()
        {
            HasText = $"{homeCity} – {countryCode}"
        });

        await cityResult.GetByRole(AriaRole.Button, new()
        {
            Name = "Vælg",
            Exact = true
        }).ClickAsync();

        // Udfyld loginoplysninger og opret brugerprofilen.
        await Page.GetByLabel("Brugernavn").FillAsync(userName);
        await Page.GetByLabel("Adgangskode").FillAsync(password);

        await Page.GetByRole(AriaRole.Button, new()
        {
            Name = "Opret profil",
            Exact = true
        }).ClickAsync();

        // Kontrollér, at registreringen viderestiller til login.
        await Expect(Page).ToHaveURLAsync("https://localhost:4200/login");

        // Log ind med den konto, testen netop har oprettet.
        await Page.GetByLabel("Brugernavn").FillAsync(userName);
        await Page.GetByLabel("Adgangskode").FillAsync(password);

        await Page.GetByRole(AriaRole.Button, new()
        {
            Name = "Log ind",
            Exact = true
        }).ClickAsync();

        // Assert - Kontrollér, at brugeren sendes til sin profil.
        await Expect(Page).ToHaveURLAsync("https://localhost:4200/profile");

        // Kontrollér, at brugerens fulde navn er gemt korrekt.
        await Expect(Page.GetByRole(AriaRole.Heading, new()
        {
            Name = expectedFullName,
            Exact = true
        })).ToBeVisibleAsync();

        // Kontrollér, at det korrekte brugernavn vises.
        await Expect(Page.GetByText(userName, new()
        {
            Exact = true
        })).ToBeVisibleAsync();

        // Kontrollér, at brugerens valgte hjemby er gemt korrekt.
        await Expect(Page.GetByText("Hjemby: Copenhagen, Denmark", new()
        {
            Exact = true
        })).ToBeVisibleAsync();
    }
}