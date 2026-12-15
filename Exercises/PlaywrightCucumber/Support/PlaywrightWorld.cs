namespace PlaywrightCucumber.Support;

/// <summary>
/// Scenario level shared state (the counterpart of the Cucumber "World").
/// Reqnroll context injection creates a new instance for every scenario and passes the same
/// instance to the hooks and the step definition classes.
/// </summary>
public class PlaywrightWorld
{
    public IPlaywright Playwright { get; set; } = null!;
    public IBrowser Browser { get; set; } = null!;
    public IBrowserContext Context { get; set; } = null!;
    public IPage Page { get; set; } = null!;
}
