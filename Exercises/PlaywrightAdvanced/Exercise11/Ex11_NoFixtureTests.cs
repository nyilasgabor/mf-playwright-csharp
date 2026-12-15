using static Microsoft.Playwright.Assertions;

namespace PlaywrightAdvanced.Exercise11;

/// <summary>
/// Exercise 11 – running tests without fixtures.
///
/// The class does NOT derive from PageTest/BrowserTest/ContextTest, so the built-in fixtures
/// (Playwright, Browser, Context, Page) are not available: creating and closing the Playwright
/// instance, the browser, the context and the page is our job.
/// Expect is available from the static Microsoft.Playwright.Assertions class.
/// </summary>
[TestFixture]
[Category("Exercise11")]
public class Ex11_NoFixtureTests
{
    [Test]
    public async Task Ex11_1_CheckLoginPageTitle()
    {
        // 1. Playwright instance  2. browser  3. context (session)  4. page
        using var playwright = await Playwright.CreateAsync();
        var browser = await playwright.Chromium.LaunchAsync(Config.LaunchOptions());
        var context = await browser.NewContextAsync();
        var page = await context.NewPageAsync();

        try
        {
            await page.GotoAsync(Config.LoginUrl);
            await Expect(page).ToHaveTitleAsync("Digital Bank");
            await Expect(page.Locator("#username")).ToBeVisibleAsync();
        }
        finally
        {
            // closing is our job as well
            await context.CloseAsync();
            await browser.CloseAsync();
        }
    }

    [Test]
    public async Task Ex11_2_SuccessfulLogin()
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(Config.LaunchOptions());
        await using var context = await browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 800 } });
        var page = await context.NewPageAsync();

        var loginPage = new LoginPage(page);
        await loginPage.NavigateAsync();
        var mainPage = await loginPage.LoginAsync(Config.Username, Config.Password);

        await Expect(page).ToHaveURLAsync(new Regex("/bank/home"));
        await Expect(mainPage.WelcomeText).ToContainTextAsync("Welcome");
    }
}
