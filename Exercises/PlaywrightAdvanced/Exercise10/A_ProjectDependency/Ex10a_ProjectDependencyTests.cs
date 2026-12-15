namespace PlaywrightAdvanced.Exercise10.A_ProjectDependency;

/// <summary>
/// Exercise 10/a – the tests of the "second project": they do not log in, they load the session
/// saved by the setup project (which ran as a precondition) into the browser context.
///
/// Run: dotnet test --filter "FullyQualifiedName~Exercise10.A_ProjectDependency"
/// </summary>
[TestFixture]
[Category("Exercise10")]
public class Ex10a_ProjectDependencyTests : PageTest
{
    // context (fixture) options: the session comes from the file saved by the setup project
    public override BrowserNewContextOptions ContextOptions() =>
        new() { StorageStatePath = AuthSetupProject.StatePath };

    [Test]
    public async Task Ex10a_1_OpenDepositPage()
    {
        var mainPage = new MainPage(Page);
        await mainPage.NavigateAsync();

        // no redirect to the login page → the session is valid
        await Expect(mainPage.WelcomeText).ToContainTextAsync("Welcome");

        var depositPage = await mainPage.OpenDepositAsync();
        await Expect(depositPage.PageTitle).ToHaveTextAsync("Deposit");
        await Expect(depositPage.Account).ToBeVisibleAsync();
    }

    [Test]
    public async Task Ex10a_2_OpenWithdrawPage()
    {
        var mainPage = new MainPage(Page);
        await mainPage.NavigateAsync();
        await Expect(Page).Not.ToHaveURLAsync(new Regex("/login"));

        await mainPage.OpenWithdrawAsync();
        await Expect(mainPage.PageTitle).ToHaveTextAsync("Withdraw");
    }
}
