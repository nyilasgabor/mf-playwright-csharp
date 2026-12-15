namespace PlaywrightAdvanced.Exercise19;

/// <summary>
/// Exercise 19 – retrying tests, with a trace of the retries.
///
///  - [Retry(2)]: at most 2 retries on failure (TS: retries: 2);
///  - TestContext.CurrentContext.CurrentRepeatCount: the number of the current retry (TS: testInfo.retry);
///  - a trace is recorded only for the retries (TS: trace: 'on-first-retry' / 'retain-on-failure').
///
/// The test tries to log in with a wrong password, so every attempt fails – INTENTIONALLY.
/// Trace files: bin/Debug/net8.0/traces/Ex19_1_FailingLogin-retry1.zip, -retry2.zip
/// </summary>
[TestFixture]
[Category("Exercise19")]
[Category("IntentionallyFailing")]
public class Ex19_RetryTests : PageTest
{
    private bool _tracing;

    [SetUp]
    public async Task StartTracingOnRetryAsync()
    {
        var attempt = TestContext.CurrentContext.CurrentRepeatCount;
        TestContext.Progress.WriteLine($"{TestContext.CurrentContext.Test.Name} – attempt {attempt + 1}");

        _tracing = attempt > 0;
        if (_tracing)
            await Context.Tracing.StartAsync(new() { Screenshots = true, Snapshots = true, Sources = true });
    }

    [TearDown]
    public async Task SaveTraceAsync()
    {
        if (!_tracing) return;

        var ctx = TestContext.CurrentContext;
        var path = Path.Combine(ctx.WorkDirectory, "traces", $"{ctx.Test.Name}-retry{ctx.CurrentRepeatCount}.zip");
        await Context.Tracing.StopAsync(new() { Path = path });
        TestContext.AddTestAttachment(path, $"trace – retry {ctx.CurrentRepeatCount}");
    }

    [Test, Retry(2)]
    public async Task Ex19_1_FailingLogin()
    {
        var loginPage = new LoginPage(Page);
        await loginPage.NavigateAsync();
        var mainPage = await loginPage.LoginAsync(Config.Username, "WrongPassword123!");

        // NUnit [Retry] retries only on an assertion failure (AssertionException), so the
        // exception of the Playwright assertion is converted into Assert.Fail.
        try
        {
            await Expect(mainPage.WelcomeText).ToBeVisibleAsync(new() { Timeout = 3000 });
        }
        catch (Exception ex) when (ex is not AssertionException)
        {
            Assert.Fail($"Login failed: {ex.Message.Split('\n')[0]}");
        }
    }
}
