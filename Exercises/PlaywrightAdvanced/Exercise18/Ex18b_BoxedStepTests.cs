namespace PlaywrightAdvanced.Exercise18;

/// <summary>
/// Exercise 18/b – an error in a test step, with a "boxed" step.
///
/// The deposit step contains an intentionally wrong locator. Without box, the error message and the
/// stack trace point inside the step (to the line of the wrong locator); with box = true the error
/// location is the line that CALLS the step, and the message starts with the step name.
/// The test fails INTENTIONALLY.
/// </summary>
[TestFixture]
[Category("Exercise18")]
[Category("IntentionallyFailing")]
public class Ex18b_BoxedStepTests : TracedTestBase
{
    [Test]
    public async Task Ex18b_1_LoginAndDepositWithBoxedError()
    {
        var mainPage = await Step.RunAsync("Login", async () =>
        {
            var loginPage = new LoginPage(Page);
            await loginPage.NavigateAsync();
            return await loginPage.LoginAsync(Config.Username, Config.Password);
        }, Context);

        await Step.RunAsync("Deposit", async () =>   // ← with box the error points here
        {
            await mainPage.OpenDepositAsync();
            // ERROR: non-existent locator
            await Page.Locator("#amount-WRONG").FillAsync("10.00", new() { Timeout = 3000 });
        }, Context, box: true);
    }
}
