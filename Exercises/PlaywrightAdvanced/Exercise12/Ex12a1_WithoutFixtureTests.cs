namespace PlaywrightAdvanced.Exercise12;

/// <summary>
/// Exercise 12/a – starting point: both tests log in by themselves (duplicated code).
/// Ex12a2 shows the same with a custom fixture.
/// </summary>
[TestFixture]
[Category("Exercise12")]
public class Ex12a1_WithoutFixtureTests : PageTest
{
    [Test]
    public async Task Ex12a1_1_OpenDepositPage()
    {
        var loginPage = new LoginPage(Page);
        await loginPage.NavigateAsync();
        var mainPage = await loginPage.LoginAsync(Config.Username, Config.Password);
        await Expect(mainPage.WelcomeText).ToBeVisibleAsync();

        var depositPage = await mainPage.OpenDepositAsync();
        await Expect(depositPage.PageTitle).ToHaveTextAsync("Deposit");
    }

    [Test]
    public async Task Ex12a1_2_OpenWithdrawPage()
    {
        var loginPage = new LoginPage(Page);
        await loginPage.NavigateAsync();
        var mainPage = await loginPage.LoginAsync(Config.Username, Config.Password);
        await Expect(mainPage.WelcomeText).ToBeVisibleAsync();

        await mainPage.OpenWithdrawAsync();
        await Expect(mainPage.PageTitle).ToHaveTextAsync("Withdraw");
    }
}
