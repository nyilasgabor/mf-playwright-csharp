using static Microsoft.Playwright.Assertions;

namespace PlaywrightAdvanced.Exercise16;

/// <summary>
/// Exercise 16 – sequential execution, three dependent tests (serial mode).
///  1. login, 2. deposit, 3. checking the result.
/// The tests share the same browser page (see <see cref="SerialFlow"/>).
///
/// Run: dotnet test --filter "FullyQualifiedName~Exercise16"
/// </summary>
[TestFixture]
[Category("Exercise16")]
public class Ex16_SerialTests : SerialFlow
{
    [Test, Order(1)]
    public async Task Ex16_1_Login()
    {
        await LoginStepAsync();
    }

    [Test, Order(2)]
    public async Task Ex16_2_Deposit()
    {
        RequirePreviousStepPassed(nameof(Ex16_1_Login));
        await DepositStepAsync();
    }

    [Test, Order(3)]
    public async Task Ex16_3_CheckResult()
    {
        RequirePreviousStepPassed(nameof(Ex16_2_Deposit));

        var accountPage = new AccountPage(Page);
        await Expect(accountPage.TransactionTable).ToBeVisibleAsync();
        await Expect(accountPage.TransactionTable).ToContainTextAsync(Config.ToDollar(DepositedAmount));
    }
}
