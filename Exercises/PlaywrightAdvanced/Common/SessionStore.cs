using static Microsoft.Playwright.Assertions;

namespace PlaywrightAdvanced.Common;

/// <summary>
/// Logs in using a separate browser, then saves the session (cookies, local storage)
/// into a storage state JSON file. Used by [SetUpFixture]/[OneTimeSetUp] methods,
/// where the PageTest fixtures are not available yet.
/// </summary>
public static class SessionStore
{
    public static async Task LoginAndSaveAsync(string statePath, string? username = null, string? password = null)
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(Config.LaunchOptions());
        var context = await browser.NewContextAsync();
        var page = await context.NewPageAsync();

        var loginPage = new LoginPage(page);
        await loginPage.NavigateAsync();
        var mainPage = await loginPage.LoginAsync(username ?? Config.Username, password ?? Config.Password);

        // save only after a successful login – otherwise the dependent tests must not run
        await Expect(mainPage.WelcomeText).ToBeVisibleAsync();

        Directory.CreateDirectory(Path.GetDirectoryName(statePath)!);
        await context.StorageStateAsync(new() { Path = statePath });
        TestContext.Progress.WriteLine($"Session saved: {statePath}");
    }
}
