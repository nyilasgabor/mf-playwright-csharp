namespace PlaywrightAdvanced.Fixtures;

/// <summary>
/// Exercise 14 – session reuse in the fixture.
///
/// The fixture itself takes care of the session:
///  - [OneTimeSetUp]: if there is no saved session (storage state) for the user yet, it logs in once
///    and saves it (protected by a lock when several test classes/workers run);
///  - ContextOptions(): the browser context of every test starts with this session → no further login;
///  - [SetUp]: opens the main page and creates the page object.
/// </summary>
public abstract class SessionFixture : PageTest
{
    private static readonly SemaphoreSlim Lock = new(1, 1);

    /// <summary>Can be overridden if the session of another user is needed.</summary>
    protected virtual string StatePath =>
        Path.Combine(Config.AuthFolder, $"session-{Config.Username}.json");

    protected MainPage MainPage { get; private set; } = null!;

    [OneTimeSetUp]
    public async Task CreateSessionAsync()
    {
        await Lock.WaitAsync();
        try
        {
            // the server-side session can expire, so a saved state older than 15 minutes is recreated
            var fresh = File.Exists(StatePath)
                        && DateTime.Now - File.GetLastWriteTime(StatePath) < TimeSpan.FromMinutes(15);
            if (!fresh)
                await SessionStore.LoginAndSaveAsync(StatePath);
            else
                TestContext.Progress.WriteLine($"Reusing the saved session: {StatePath}");
        }
        finally
        {
            Lock.Release();
        }
    }

    public override BrowserNewContextOptions ContextOptions() =>
        new() { StorageStatePath = StatePath };

    [SetUp]
    public async Task OpenMainPageAsync()
    {
        MainPage = new MainPage(Page);
        await MainPage.NavigateAsync();
    }
}
