namespace PlaywrightAdvanced.Exercise12;

/// <summary>
/// Exercise 12/a – a custom fixture in the SAME file.
///
/// In .NET a custom fixture is a base class derived from PageTest:
///  - the [SetUp] method is the "setup" part of the fixture (navigation + login + page object creation),
///  - the shared property (MainPage) is the fixture itself, which the tests receive,
///  - every test gets its own, isolated instance (the [SetUp] runs for each test).
/// </summary>
public abstract class LoggedInPageFixture : PageTest
{
    /// <summary>The fixture: the main page reached after login.</summary>
    protected MainPage MainPage { get; private set; } = null!;

    [SetUp]
    public async Task FixtureSetup()
    {
        var loginPage = new LoginPage(Page);
        await loginPage.NavigateAsync();
        MainPage = await loginPage.LoginAsync(Config.Username, Config.Password);
        await Expect(MainPage.WelcomeText).ToBeVisibleAsync();
    }

    [TearDown]
    public void FixtureTeardown()
    {
        // cleanup could go here (e.g. logout); the context is closed by PageTest
        TestContext.Progress.WriteLine($"Fixture teardown: {TestContext.CurrentContext.Test.Name}");
    }
}

[TestFixture]
[Category("Exercise12")]
public class Ex12a2_OwnFixtureTests : LoggedInPageFixture
{
    [Test]
    public async Task Ex12a2_1_OpenDepositPage()
    {
        var depositPage = await MainPage.OpenDepositAsync();
        await Expect(depositPage.PageTitle).ToHaveTextAsync("Deposit");
    }

    [Test]
    public async Task Ex12a2_2_OpenWithdrawPage()
    {
        await MainPage.OpenWithdrawAsync();
        await Expect(MainPage.PageTitle).ToHaveTextAsync("Withdraw");
    }
}
