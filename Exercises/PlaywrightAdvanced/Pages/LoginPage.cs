namespace PlaywrightAdvanced.Pages;

/// <summary>Digital Bank – login page (Page Object).</summary>
public class LoginPage
{
    private readonly IPage _page;
    private bool _cookieHandlerRegistered;

    public LoginPage(IPage page) => _page = page;

    public ILocator Username => _page.Locator("#username");
    public ILocator Password => _page.Locator("#password");
    public ILocator SignInButton => _page.GetByRole(AriaRole.Button, new() { Name = "Sign in" });
    public ILocator ErrorMessage => _page.Locator(".alert-danger");

    public async Task NavigateAsync()
    {
        if (!_cookieHandlerRegistered)
        {
            await CookieBanner.AcceptAutomaticallyAsync(_page);
            _cookieHandlerRegistered = true;
        }
        await _page.GotoAsync(Config.LoginUrl);
    }

    /// <summary>Logs in and returns the next Page Object (the main page).</summary>
    public async Task<MainPage> LoginAsync(string username, string password)
    {
        await Username.FillAsync(username);
        await Password.FillAsync(password);
        await SignInButton.ClickAsync();
        return new MainPage(_page);
    }
}
