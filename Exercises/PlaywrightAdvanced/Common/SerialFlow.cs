using static Microsoft.Playwright.Assertions;

namespace PlaywrightAdvanced.Common;

/// <summary>
/// Common base class for dependent (serial) tests – exercises 16 and 20.
///
/// The .NET counterpart of the TS <c>test.describe.configure({ mode: 'serial' })</c>:
///  - [NonParallelizable] + [Order(n)]: the tests run one after another, in a fixed order;
///  - one browser page for the whole class ([OneTimeSetUp]) → the tests can build on each other's state;
///  - if a step fails, the steps depending on it are skipped (Assert.Ignore), just like in serial mode.
/// </summary>
[NonParallelizable]
public abstract class SerialFlow
{
    private readonly HashSet<string> _passedSteps = new();
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;

    protected IBrowserContext Context { get; private set; } = null!;
    protected IPage Page { get; private set; } = null!;
    protected decimal DepositedAmount { get; set; }

    [OneTimeSetUp]
    public async Task LaunchBrowserAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(Config.LaunchOptions());
        await NewContextAsync();
    }

    [OneTimeTearDown]
    public async Task CloseBrowserAsync()
    {
        await _browser.CloseAsync();
        _playwright.Dispose();
    }

    [TearDown]
    public void RecordStepResult()
    {
        var ctx = TestContext.CurrentContext;
        if (ctx.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Passed)
            _passedSteps.Add(ctx.Test.MethodName!);
    }

    /// <summary>Skips the test if the step it depends on has not passed.</summary>
    protected void RequirePreviousStepPassed(string previousStep)
    {
        if (!_passedSteps.Contains(previousStep))
            Assert.Ignore($"Skipped: the previous step ({previousStep}) did not pass (serial mode).");
    }

    /// <summary>A new, clean browser context and page (e.g. on retry).</summary>
    protected async Task NewContextAsync()
    {
        if (Context is not null)
            await Context.CloseAsync();
        Context = await _browser.NewContextAsync();
        Page = await Context.NewPageAsync();
    }

    // --- the steps of the flow, so that they can be called again on retry ---

    protected async Task LoginStepAsync()
    {
        var loginPage = new LoginPage(Page);
        await loginPage.NavigateAsync();
        var mainPage = await loginPage.LoginAsync(Config.Username, Config.Password);
        await Expect(mainPage.WelcomeText).ToContainTextAsync("Welcome");
    }

    protected async Task DepositStepAsync()
    {
        var mainPage = new MainPage(Page);
        var depositPage = await mainPage.OpenDepositAsync();
        DepositedAmount = Config.RandomAmount();
        await depositPage.DepositAsync(DepositedAmount);
        TestContext.Progress.WriteLine($"Deposited: {Config.ToDollar(DepositedAmount)}");
    }
}
