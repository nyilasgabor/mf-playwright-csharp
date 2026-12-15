namespace PlaywrightAdvanced.Exercise10.B_GlobalSetup;

/// <summary>
/// Exercise 10/b – globalSetup and globalTeardown in a single "project".
///
/// .NET counterpart: [SetUpFixture] with [OneTimeSetUp] (globalSetup) + [OneTimeTearDown] (globalTeardown).
///  - globalSetup: logs in and saves the session once, at the start of the run;
///  - globalTeardown: deletes the session file at the end of the run (cleanup).
///
/// Note: if the [SetUpFixture] class is placed OUTSIDE any namespace (global namespace), it runs
/// before/after the whole assembly – i.e. all tests – which is exactly the TS globalSetup/globalTeardown.
/// In this sample it is placed in a namespace so that it does not slow down the tests of the other exercises.
/// </summary>
[SetUpFixture]
public class GlobalSetup
{
    public static string StatePath => Path.Combine(Config.AuthFolder, "ex10b-global.json");

    [OneTimeSetUp]
    public async Task GlobalSetupAsync()
    {
        TestContext.Progress.WriteLine("[globalSetup] logging in and saving the session");
        await SessionStore.LoginAndSaveAsync(StatePath);
    }

    [OneTimeTearDown]
    public void GlobalTeardown()
    {
        TestContext.Progress.WriteLine("[globalTeardown] deleting the session file");
        if (File.Exists(StatePath))
            File.Delete(StatePath);
    }
}
