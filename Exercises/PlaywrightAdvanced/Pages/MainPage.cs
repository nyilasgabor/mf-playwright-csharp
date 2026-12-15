namespace PlaywrightAdvanced.Pages;

/// <summary>Digital Bank – main page after login, with the left side menu (Page Object).</summary>
public class MainPage
{
    private readonly IPage _page;

    public MainPage(IPage page) => _page = page;

    public IPage Page => _page;

    /// <summary>The "Welcome &lt;first name&gt;" text in the breadcrumb bar.</summary>
    public ILocator WelcomeText => _page.Locator("ol.breadcrumb li.active");
    public ILocator PageTitle => _page.Locator("#page-title");

    /// <summary>The titles of the left side menu (e.g. "Banking Accounts", "Transactions / Transfers").</summary>
    public ILocator MenuTitles => _page.Locator("#left-panel h3.menu-title");

    public ILocator HomeMenu => _page.Locator("#home-menu-item");
    public ILocator DepositMenu => _page.Locator("#deposit-menu-item");
    public ILocator WithdrawMenu => _page.Locator("#withdraw-menu-item");

    public async Task NavigateAsync() => await _page.GotoAsync(Config.HomeUrl);

    public async Task<DepositPage> OpenDepositAsync()
    {
        await DepositMenu.ClickAsync();
        return new DepositPage(_page);
    }

    public async Task OpenWithdrawAsync() => await WithdrawMenu.ClickAsync();
}
