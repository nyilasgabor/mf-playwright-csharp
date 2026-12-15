namespace PlaywrightAdvanced.Pages;

/// <summary>
/// Digital Bank – account view (checking/savings view); the page redirects here after a successful deposit.
/// </summary>
public class AccountPage
{
    private readonly IPage _page;

    public AccountPage(IPage page) => _page = page;

    public ILocator TransactionTable => _page.Locator("#transactionTable");
    public ILocator FirstTransaction => TransactionTable.Locator("tbody tr").First;
}
