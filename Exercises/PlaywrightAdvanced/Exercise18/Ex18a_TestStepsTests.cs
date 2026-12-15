namespace PlaywrightAdvanced.Exercise18;

/// <summary>
/// Exercise 18/a – login and deposit with the Page Object Model, split into test steps.
/// Run (the steps are also visible on the console):
///   dotnet test --filter "FullyQualifiedName~Exercise18.Ex18a" --logger "console;verbosity=detailed"
/// </summary>
[TestFixture]
[Category("Exercise18")]
public class Ex18a_TestStepsTests : TracedTestBase
{
    [Test]
    public async Task Ex18a_1_LoginAndDeposit()
    {
        var amount = Config.RandomAmount();

        var mainPage = await Step.RunAsync("Login", async () =>
        {
            var loginPage = new LoginPage(Page);
            await loginPage.NavigateAsync();
            var page = await loginPage.LoginAsync(Config.Username, Config.Password);
            await Expect(page.WelcomeText).ToContainTextAsync("Welcome");
            return page;
        }, Context);

        var accountPage = await Step.RunAsync($"Deposit: {Config.ToDollar(amount)}", async () =>
        {
            var depositPage = await mainPage.OpenDepositAsync();
            return await depositPage.DepositAsync(amount);
        }, Context);

        await Step.RunAsync("The deposit appears among the transactions", async () =>
        {
            await Expect(accountPage.TransactionTable).ToContainTextAsync(Config.ToDollar(amount));
        }, Context);
    }
}
