using System.Globalization;

namespace PlaywrightAdvanced.Pages;

/// <summary>Digital Bank – Deposit page (Page Object).</summary>
public class DepositPage
{
    private readonly IPage _page;

    public DepositPage(IPage page) => _page = page;

    public ILocator PageTitle => _page.Locator("#page-title");
    public ILocator Account => _page.Locator("#selectedAccount");
    public ILocator Amount => _page.Locator("input[name$='amount']");
    public ILocator SubmitButton => _page.GetByRole(AriaRole.Button, new() { Name = "Submit" });

    /// <summary>Deposits to the account at the given index of the list (index 0 is the "Select Account" placeholder).</summary>
    public async Task<AccountPage> DepositAsync(decimal amount, int accountIndex = 1)
    {
        await Account.SelectOptionAsync(new SelectOptionValue { Index = accountIndex });
        await Amount.FillAsync(amount.ToString("0.00", CultureInfo.InvariantCulture));
        await SubmitButton.ClickAsync();
        return new AccountPage(_page);
    }
}
