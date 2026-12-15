namespace PlaywrightAdvanced.Exercise21;

/// <summary>
/// Exercise 21 – printing logs.
///
/// Playwright for .NET has no Logger option known from TS (launch({ logger })). There are two options:
///  1. Playwright's internal API log: the DEBUG=pw:api environment variable – see debug-logging.runsettings:
///       dotnet test --settings Exercise21/debug-logging.runsettings --filter "FullyQualifiedName~Exercise21"
///  2. custom logging by subscribing to the Page/Context events (this test); the log is attached to the report.
/// </summary>
/// 
/// 
/// <!--
///  Exercise 21 – enabling Playwright's internal API log (DEBUG=pw:api).
///  Run:
///    dotnet test --settings Exercise21/debug-logging.runsettings --filter "FullyQualifiedName~Exercise21" --logger "console;verbosity=detailed"
///-->

[TestFixture]
[Category("Exercise21")]
public class Ex21_LoggingTests : PageTest
{
    private readonly List<string> _log = new();

    private void Log(string level, string message)
    {
        var line = $"{DateTime.Now:HH:mm:ss.fff} [{level}] {message}";
        _log.Add(line);
        TestContext.Progress.WriteLine(line);
    }

    [SetUp]
    public void EnableLogging()
    {
        _log.Clear();
        Page.Console += (_, msg) => Log($"console:{msg.Type}", msg.Text);
        Page.PageError += (_, error) => Log("pageerror", error);
        Page.Request += (_, req) => { if (req.ResourceType is "document" or "fetch" or "xhr") Log("request", $"{req.Method} {req.Url}"); };
        Page.Response += (_, res) => { if (res.Request.ResourceType is "document" or "fetch" or "xhr") Log("response", $"{res.Status} {res.Url}"); };
        Page.RequestFailed += (_, req) => Log("requestfailed", $"{req.Url} – {req.Failure}");
        Page.FrameNavigated += (_, frame) => { if (frame == Page.MainFrame) Log("navigation", frame.Url); };
        Page.Dialog += (_, dialog) => Log("dialog", dialog.Message);
    }

    [TearDown]
    public async Task AttachLogAsync()
    {
        var path = Path.Combine(TestContext.CurrentContext.WorkDirectory, "logs",
            $"{TestContext.CurrentContext.Test.Name}.log");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllLinesAsync(path, _log);
        TestContext.AddTestAttachment(path, "Run log");
    }

    [Test]
    public async Task Ex21_1_LoginWithLogging()
    {
        Log("test", "Starting login");
        var loginPage = new LoginPage(Page);
        await loginPage.NavigateAsync();
        var mainPage = await loginPage.LoginAsync(Config.Username, Config.Password);
        await Expect(mainPage.WelcomeText).ToContainTextAsync("Welcome");

        Log("test", "Opening the Deposit page");
        var depositPage = await mainPage.OpenDepositAsync();
        await Expect(depositPage.PageTitle).ToHaveTextAsync("Deposit");

        Assert.That(_log, Has.Some.Contains("[navigation]"), "The log must contain navigation entries");
    }
}
