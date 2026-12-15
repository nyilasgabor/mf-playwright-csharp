namespace PlaywrightAdvanced.Exercise15.C_FullyParallel;

/// <summary>Exercise 15/c – second file, in fully parallel mode.</summary>
[TestFixture]
[Parallelizable(ParallelScope.All)]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
[Category("Exercise15")]
public class Ex15c_SecondFileTests : PageTest
{
    [Test]
    public async Task Ex15c_3_ThirdTest()
    {
        WorkerLog.Write("start");
        await Page.GotoAsync(Config.IssueReportUrl);
        await Expect(Page.Locator("h1")).ToContainTextAsync("hibabejelentő oldal");
        await Task.Delay(1500);
        WorkerLog.Write("end");
    }
}
