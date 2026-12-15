using PlaywrightAdvanced.Fixtures;

namespace PlaywrightAdvanced.Exercise14;

/// <summary>
/// Exercise 14 – two tests using the session handled in the fixture:
/// the login happens only once, the tests start in a logged-in state.
/// </summary>
[TestFixture]
[Category("Exercise14")]
public class Ex14_SessionFixtureTests : SessionFixture
{
    [Test]
    public async Task Ex14_1_OpenDepositPage()
    {
        await Expect(MainPage.WelcomeText).ToContainTextAsync("Welcome");

        var depositPage = await MainPage.OpenDepositAsync();
        await Expect(depositPage.PageTitle).ToHaveTextAsync("Deposit");
    }

    [Test]
    public async Task Ex14_2_OpenWithdrawPage()
    {
        await Expect(Page).Not.ToHaveURLAsync(new Regex("/login"));

        await MainPage.OpenWithdrawAsync();
        await Expect(MainPage.PageTitle).ToHaveTextAsync("Withdraw");
    }
}
