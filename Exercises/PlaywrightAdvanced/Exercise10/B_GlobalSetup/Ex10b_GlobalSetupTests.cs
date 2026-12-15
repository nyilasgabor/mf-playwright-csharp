namespace PlaywrightAdvanced.Exercise10.B_GlobalSetup;

/// <summary>
/// Exercise 10/b – the tests use the session saved by the globalSetup.
///
/// Run: dotnet test --filter "FullyQualifiedName~Exercise10.B_GlobalSetup"
/// </summary>
[TestFixture]
[Category("Exercise10")]
public class Ex10b_GlobalSetupTests : PageTest
{
    public override BrowserNewContextOptions ContextOptions() =>
        new() { StorageStatePath = GlobalSetup.StatePath };

    [Test]
    public async Task Ex10b_1_OpenDepositPage()
    {
        var mainPage = new MainPage(Page);
        await mainPage.NavigateAsync();
        var depositPage = await mainPage.OpenDepositAsync();

        await Expect(depositPage.PageTitle).ToHaveTextAsync("Deposit");
    }

    [Test]
    public async Task Ex10b_2_LeftMenuIsVisible()
    {
        var mainPage = new MainPage(Page);
        await mainPage.NavigateAsync();

        await Expect(mainPage.WelcomeText).ToContainTextAsync("Welcome");
        await Expect(mainPage.DepositMenu).ToBeVisibleAsync();
        await Expect(mainPage.WithdrawMenu).ToBeVisibleAsync();
    }
}
