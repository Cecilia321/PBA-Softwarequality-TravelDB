using Microsoft.Playwright;
using TravelApp.EndToEndTests.Setup;

namespace TravelApp.EndToEndTests.LoginTests.P8_P9;

[Collection("EndToEnd")]
public class LoginTests : EndToEndTestBase
{
    // Loginoplysninger til den seedede testbruger.
    private const string UserName = "anna_test";
    private const string Password = "TravelDemo!Anna2026";

    // P8-T01 - FR-02: Login med gyldige legitimationsoplysninger.
    // End-to-End UI Testing - Happy Path.
    [Fact]
    public async Task Login_WhenCredentialsAreValid_ShouldShowTheUsersProfile()
    {
        // Arrange - Åbn loginformularen.
        const string expectedFullName = "Anna Jensen";

        await Page.GotoAsync("/login");

        // Act - Log ind med gyldige loginoplysninger.
        await SubmitLoginFormAsync();

        // Assert - Kontrollér, at brugeren sendes til sin profil.
        await Expect(Page).ToHaveURLAsync("https://localhost:4200/profile");

        // Kontrollér, at den korrekte brugers navn og brugernavn vises.
        await Expect(Page.GetByRole(AriaRole.Heading, new()
        {
            Name = expectedFullName,
            Exact = true
        })).ToBeVisibleAsync();

        await Expect(Page.GetByText(UserName, new()
        {
            Exact = true
        })).ToBeVisibleAsync();
    }

    // P9-T01 - FR-04: Logout med en aktiv session.
    // End-to-End UI Testing - Happy Path.
    [Fact]
    public async Task Logout_WhenUserIsSignedIn_ShouldEndTheSession()
    {
        // Arrange - Log ind, så testen har sin egen session.
        await Page.GotoAsync("/login");
        await SubmitLoginFormAsync();

        await Expect(Page).ToHaveURLAsync("https://localhost:4200/profile");

        // Act - Log ud gennem navigationen.
        await Page.GetByRole(AriaRole.Button, new()
        {
            Name = "Log ud",
            Exact = true
        }).ClickAsync();

        // Assert - Kontrollér, at Log ind vises i navigationen igen.
        await Expect(Page.GetByRole(AriaRole.Link, new()
        {
            Name = "Log ind",
            Exact = true
        })).ToBeVisibleAsync();

        // Forsøg at tilgå den beskyttede profil efter logout.
        await Page.GotoAsync("/profile");

        // Kontrollér, at brugeren sendes tilbage til login,
        // fordi brugeren ikke længere er autentificeret.
        await Expect(Page).ToHaveURLAsync("https://localhost:4200/login");
    }

    // Fælles hjælpemetode, der udfylder og indsender loginformularen.
    // Genbruges af begge tests for at undgå duplikeret kode.
    private async Task SubmitLoginFormAsync()
    {
        await Page.GetByLabel("Brugernavn").FillAsync(UserName);
        await Page.GetByLabel("Adgangskode").FillAsync(Password);

        await Page.GetByRole(AriaRole.Button, new()
        {
            Name = "Log ind",
            Exact = true
        }).ClickAsync();
    }
}