namespace PlaywrightAdvanced.Exercise10.A_ProjectDependency;

/// <summary>
/// Exercise 10/a – the "setup" project.
///
/// In .NET the counterpart of Playwright (TS) projects and the <c>dependencies</c> keyword is [SetUpFixture]:
///  - the [OneTimeSetUp] method of a [SetUpFixture] class runs once before ALL tests of its namespace
///    (here: Exercise10.A_ProjectDependency) → this is the "first project" that logs in and saves the session;
///  - if the precondition fails, the tests of the namespace do NOT run → this is the dependency;
///  - the "second project" is the test class of the namespace, which uses the saved session (StorageStatePath).
/// </summary>
[SetUpFixture]
public class AuthSetupProject
{
    public static string StatePath => Path.Combine(Config.AuthFolder, "ex10a-jsmith.json");

    [OneTimeSetUp]
    public async Task LoginAndSaveSession()
    {
        TestContext.Progress.WriteLine("[setup project] logging in and saving the session...");
        await SessionStore.LoginAndSaveAsync(StatePath);
    }
}
