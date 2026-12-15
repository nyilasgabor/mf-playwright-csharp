namespace PlaywrightAdvanced.Exercise15.A_Default;

/// <summary>Exercise 15 – parallel test execution, second test file with one test case.</summary>
[TestFixture]
[Parallelizable(ParallelScope.Self)]
[Category("Exercise15")]
public class Ex15a_SecondFileTests : PageTest
{
    [Test]
    public async Task Ex15a_3_ThirdTest()
    {
        WorkerLog.Write("start");
        await Page.GotoAsync(Config.IssueReportUrl);
        await Expect(Page.Locator("h1")).ToContainTextAsync("hibabejelentő oldal");
        await Task.Delay(1500);
        WorkerLog.Write("end");
    }
}
