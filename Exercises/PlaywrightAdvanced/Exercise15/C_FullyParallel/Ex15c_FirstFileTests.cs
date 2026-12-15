namespace PlaywrightAdvanced.Exercise15.C_FullyParallel;

/// <summary>
/// Exercise 15/c – fully parallel execution (the counterpart of TS fullyParallel: true).
///
/// [Parallelizable(ParallelScope.All)]: the class AND the tests inside it run in parallel.
/// [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]: every test gets its own class instance,
/// so the Page/Context fixtures do not collide between tests running in parallel.
///
/// Run: dotnet test --filter "FullyQualifiedName~Exercise15.C_"
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.All)]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
[Category("Exercise15")]
public class Ex15c_FirstFileTests : PageTest
{
    [Test]
    public async Task Ex15c_1_FirstTest()
    {
        WorkerLog.Write("start");
        await Page.GotoAsync(Config.LoginUrl);
        await Expect(Page).ToHaveTitleAsync("Digital Bank");
        await Task.Delay(1500);
        WorkerLog.Write("end");
    }

    [Test]
    public async Task Ex15c_2_SecondTest()
    {
        WorkerLog.Write("start");
        await Page.GotoAsync(Config.SignupUrl);
        await Expect(Page.Locator("#firstName")).ToBeVisibleAsync();
        await Task.Delay(1500);
        WorkerLog.Write("end");
    }
}
