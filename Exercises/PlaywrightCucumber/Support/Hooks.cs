namespace PlaywrightCucumber.Support;

/// <summary>
/// Hooks: starting/closing the browser for each scenario, and taking a screenshot on failure (exercise 28/b).
///
/// Under Reqnroll there is no PageTest base class and no .runsettings Playwright section, so we
/// start the browser ourselves. Environment variables: BROWSER=chromium|firefox|webkit, HEADED=1 (headed mode).
/// </summary>
[Binding]
public class Hooks
{
    private readonly PlaywrightWorld _world;
    private readonly ScenarioContext _scenario;
    private readonly IReqnrollOutputHelper _output;

    public Hooks(PlaywrightWorld world, ScenarioContext scenario, IReqnrollOutputHelper output)
    {
        _world = world;
        _scenario = scenario;
        _output = output;
    }

    [BeforeScenario]
    public async Task LaunchBrowserAsync()
    {
        var headed = Environment.GetEnvironmentVariable("HEADED") == "1";
        _world.Playwright = await Playwright.CreateAsync();
        var browserType = (Environment.GetEnvironmentVariable("BROWSER") ?? "chromium") switch
        {
            "firefox" => _world.Playwright.Firefox,
            "webkit" => _world.Playwright.Webkit,
            _ => _world.Playwright.Chromium
        };
        _world.Browser = await browserType.LaunchAsync(new() { Headless = !headed, SlowMo = headed ? 300 : 0 });
        _world.Context = await _world.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        _world.Page = await _world.Context.NewPageAsync();
    }

    [AfterScenario]
    public async Task TakeScreenshotOnFailureAsync()
    {
        if (_scenario.TestError is null)
            return;

        var name = string.Concat(_scenario.ScenarioInfo.Title.Select(c => char.IsLetterOrDigit(c) ? c : '_'));
        var path = Path.Combine(TestContext.CurrentContext.WorkDirectory, "screenshots", $"{name}.png");
        await _world.Page.ScreenshotAsync(new() { Path = path, FullPage = true });

        _output.WriteLine($"Failure – screenshot: {path}");
        _output.AddAttachment(path);                                  // into the Cucumber (HTML/ndjson) report
        TestContext.AddTestAttachment(path, "Screenshot at the time of the failure"); // into the TRX/HTML logger
    }

    [AfterScenario(Order = 10_000)] // runs after the screenshot
    public async Task CloseBrowserAsync()
    {
        await _world.Context.CloseAsync();
        await _world.Browser.CloseAsync();
        _world.Playwright.Dispose();
    }
}
