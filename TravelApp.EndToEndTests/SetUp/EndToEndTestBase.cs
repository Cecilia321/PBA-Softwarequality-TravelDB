using Microsoft.Playwright;
using Microsoft.Playwright.Xunit.v3;

namespace TravelApp.EndToEndTests.Setup;

public abstract class EndToEndTestBase : PageTest
{
    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
            BaseURL = "https://localhost:4200",
            IgnoreHTTPSErrors = true
        };
    }

    public override async ValueTask InitializeAsync()
    {
        await EndToEndDatabaseReset.ResetAsync();

        await base.InitializeAsync();
    }
}