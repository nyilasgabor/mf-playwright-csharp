namespace PlaywrightTests;
using Microsoft.Playwright.NUnit;
using Microsoft.Playwright;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class Tests : PageTest
{
    [Test]
    public async Task MyTest()
    {
        await Page.GotoAsync("https://eng.digitalbank.masterfield.hu/bank/login");
        // Assert.That(await Page.TitleAsync(), Is.EqualTo("Digital Bank"));
        await Expect(Page).ToHaveTitleAsync("Digital Bank");
    }
}