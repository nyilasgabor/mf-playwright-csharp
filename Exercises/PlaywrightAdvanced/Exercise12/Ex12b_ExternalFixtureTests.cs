using PlaywrightAdvanced.Fixtures;

namespace PlaywrightAdvanced.Exercise12;

/// <summary>Exercise 12/b – the fixture comes from an external file (Fixtures/LoggedInTest.cs).</summary>
[TestFixture]
[Category("Exercise12")]
public class Ex12b_ExternalFixtureTests : LoggedInTest
{
    [Test]
    public async Task Ex12b_1_OpenDepositPage()
    {
        var depositPage = await MainPage.OpenDepositAsync();
        await Expect(depositPage.PageTitle).ToHaveTextAsync("Deposit");
        await Expect(depositPage.SubmitButton).ToBeVisibleAsync();
    }

    [Test]
    public async Task Ex12b_2_OpenWithdrawPage()
    {
        await MainPage.OpenWithdrawAsync();
        await Expect(MainPage.PageTitle).ToHaveTextAsync("Withdraw");
    }
}
