namespace PlaywrightAdvanced.Exercise22;

/// <summary>
/// Exercise 22 – checking console logs with IConsoleMessage.
///
/// The Page.Console event fires for every browser console message (IConsoleMessage: Type, Text, Location, Args, Page).
/// We collect the messages of type "error" – and the unhandled JS exceptions (Page.PageError) –
/// and if there are any, the test goes into the failed state.
///
/// Note: the DBank login page currently has JavaScript errors (e.g. "Chart is not defined"),
/// so the second test fails in the current state – this is exactly what it has to detect.
/// </summary>
[TestFixture]
[Category("Exercise22")]
public class Ex22_ConsoleLogTests : PageTest
{
    private readonly List<string> _errors = new();

    [SetUp]
    public void StartConsoleMonitoring()
    {
        _errors.Clear(); // the test class instance is shared between the tests
        Page.Console += (_, msg) =>
        {
            TestContext.Progress.WriteLine($"[console:{msg.Type}] {msg.Text}");
            if (msg.Type == "error")
                _errors.Add($"console.error: {msg.Text} ({msg.Location})");
        };
        Page.PageError += (_, error) => _errors.Add($"pageerror: {error.Split('\n')[0]}");
    }

    private void AssertNoConsoleErrors() =>
        Assert.That(_errors, Is.Empty,
            "Console message(s) of type error appeared:" + Environment.NewLine + string.Join(Environment.NewLine, _errors));

    [Test]
    public async Task Ex22_1_IssueReportPageHasNoConsoleErrors()
    {
        await Page.GotoAsync(Config.IssueReportUrl);
        await Expect(Page.Locator("#form-title-id")).ToBeVisibleAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        AssertNoConsoleErrors();
    }

    [Test]
    public async Task Ex22_2_DBankLoginPageHasNoConsoleErrors()
    {
        var loginPage = new LoginPage(Page);
        await loginPage.NavigateAsync();
        await Expect(loginPage.SignInButton).ToBeVisibleAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        AssertNoConsoleErrors();
    }
}
