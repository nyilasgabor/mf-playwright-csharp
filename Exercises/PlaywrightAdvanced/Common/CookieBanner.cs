namespace PlaywrightAdvanced.Common;

/// <summary>
/// Handles the cookie consent dialog ("OK" button) shown on the DBank pages.
/// The dialog covers the whole page, so it has to be accepted before clicking anything.
/// </summary>
public static class CookieBanner
{
    private const string OkButton = ".cc-nb-okagree";

    /// <summary>
    /// Locator handler: whenever the cookie dialog appears before an action,
    /// Playwright clicks its "OK" button automatically.
    /// </summary>
    public static Task AcceptAutomaticallyAsync(IPage page) =>
        page.AddLocatorHandlerAsync(page.Locator(OkButton), async button => await button.ClickAsync());

    /// <summary>Accepts the dialog if it appears within a few seconds.</summary>
    public static async Task AcceptIfVisibleAsync(IPage page, float timeoutMs = 3000)
    {
        var button = page.Locator(OkButton);
        try
        {
            await button.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = timeoutMs });
            await button.ClickAsync();
        }
        catch (TimeoutException)
        {
            // the cookie dialog did not appear (e.g. it has already been accepted) – nothing to do
        }
    }
}
