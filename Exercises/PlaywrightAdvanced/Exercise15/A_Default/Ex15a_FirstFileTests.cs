namespace PlaywrightAdvanced.Exercise15.A_Default;

/// <summary>
/// Exercise 15 – parallel test execution, first test file with two test cases.
///
/// Default behaviour (the Playwright NUnit test classes run as [Parallelizable(ParallelScope.Self)]):
/// the test CLASSES (files) run in parallel, the tests inside a class run one after another.
/// The number of workers comes from NUnit/NumberOfTestWorkers in .runsettings.
///
/// a) default:            dotnet test --filter "FullyQualifiedName~Exercise15.A_"
/// b) fully sequential:   dotnet test --filter "FullyQualifiedName~Exercise15.A_" -- NUnit.NumberOfTestWorkers=1
/// c) fully parallel:     see the C_FullyParallel folder
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Self)] // this is the default, written out for demonstration only
[Category("Exercise15")]
public class Ex15a_FirstFileTests : PageTest
{
    [Test]
    public async Task Ex15a_1_FirstTest()
    {
        WorkerLog.Write("start");
        await Page.GotoAsync(Config.LoginUrl);
        await Expect(Page).ToHaveTitleAsync("Digital Bank");
        await Task.Delay(1500); // so that the parallelism is clearly visible in the timestamps
        WorkerLog.Write("end");
    }

    [Test]
    public async Task Ex15a_2_SecondTest()
    {
        WorkerLog.Write("start");
        await Page.GotoAsync(Config.SignupUrl);
        await Expect(Page.Locator("#firstName")).ToBeVisibleAsync();
        await Task.Delay(1500);
        WorkerLog.Write("end");
    }
}
