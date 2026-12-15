using static Microsoft.Playwright.Assertions;

namespace PlaywrightAdvanced.Exercise20;

/// <summary>
/// Exercise 20 – retrying tests in serial mode.
///
/// The flow of exercise 16, but the last test uses a WRONG locator on the first attempt
/// and the correct one on the retry ([Retry]).
///
/// Difference from TS Playwright: there, in serial mode the WHOLE group is retried.
/// NUnit [Retry] repeats only the failed test, so at the beginning of the retry we re-run
/// the whole flow ourselves (new context → login → deposit).
///
/// Note: NUnit [Retry] retries only on an ASSERTION failure (AssertionException), not on other
/// exceptions (e.g. a Playwright TimeoutException) – that is why the failure is reported with Assert.
///
/// Run: dotnet test --filter "FullyQualifiedName~Exercise20" --logger "console;verbosity=detailed"
/// </summary>
[TestFixture]
[Category("Exercise20")]
public class Ex20_SerialRetryTests : SerialFlow
{
    [Test, Order(1)]
    public async Task Ex20_1_Login()
    {
        await LoginStepAsync();
    }

    [Test, Order(2)]
    public async Task Ex20_2_Deposit()
    {
        RequirePreviousStepPassed(nameof(Ex20_1_Login));
        await DepositStepAsync();
    }

    [Test, Order(3), Retry(2)]
    public async Task Ex20_3_CheckResult()
    {
        RequirePreviousStepPassed(nameof(Ex20_2_Deposit));

        var attempt = TestContext.CurrentContext.CurrentRepeatCount; // 0 = first run
        TestContext.Progress.WriteLine($"Ex20_3_CheckResult – attempt {attempt + 1}");

        if (attempt > 0)
        {
            // serial retry: the whole flow is executed again
            await NewContextAsync();
            await LoginStepAsync();
            await DepositStepAsync();
        }

        // an intentionally wrong locator on the first run, the correct one on the retry
        var locator = attempt == 0 ? "#transactionTable-WRONG" : "#transactionTable";
        var table = Page.Locator(locator);

        Assert.That(await table.IsVisibleAsync(), Is.True, $"The transaction table was not found: '{locator}'");
        await Expect(table).ToContainTextAsync(Config.ToDollar(DepositedAmount));
    }
}
