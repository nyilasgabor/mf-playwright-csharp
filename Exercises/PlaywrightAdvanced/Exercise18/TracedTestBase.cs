namespace PlaywrightAdvanced.Exercise18;

/// <summary>
/// Base class for the tests of exercise 18: a trace is recorded for every test, so the steps
/// (Tracing.GroupAsync) are shown as groups, in a tree structure, in the Trace Viewer.
/// Open: pwsh bin/Debug/net8.0/playwright.ps1 show-trace bin/Debug/net8.0/traces/&lt;test&gt;.zip
/// </summary>
public abstract class TracedTestBase : PageTest
{
    [SetUp]
    public async Task StartTracingAsync()
    {
        await Context.Tracing.StartAsync(new()
        {
            Title = TestContext.CurrentContext.Test.Name,
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });
    }

    [TearDown]
    public async Task SaveTraceAsync()
    {
        var path = Path.Combine(TestContext.CurrentContext.WorkDirectory, "traces",
            $"{TestContext.CurrentContext.Test.Name}.zip");
        await Context.Tracing.StopAsync(new() { Path = path });
        TestContext.AddTestAttachment(path, "Playwright trace");
    }
}
