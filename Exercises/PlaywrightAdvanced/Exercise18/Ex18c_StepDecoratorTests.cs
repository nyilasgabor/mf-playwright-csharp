namespace PlaywrightAdvanced.Exercise18;

/// <summary>The bank actions that can be decorated (the proxy works through an interface).</summary>
public interface IBankActions
{
    Task LoginAsync(string username, string password);
    Task<AccountPage> DepositAsync(decimal amount);
}

/// <summary>
/// Page Object level actions, with a [Step] "decorator" on the methods.
/// The [Step] attribute is the counterpart of the TS @step decorator.
/// </summary>
public class BankActions : IBankActions
{
    private readonly IPage _page;

    public BankActions(IPage page) => _page = page;

    [Step("Login")]
    public async Task LoginAsync(string username, string password)
    {
        var loginPage = new LoginPage(_page);
        await loginPage.NavigateAsync();
        await loginPage.LoginAsync(username, password);
    }

    [Step("Deposit")]
    public async Task<AccountPage> DepositAsync(decimal amount)
    {
        var depositPage = await new MainPage(_page).OpenDepositAsync();
        return await depositPage.DepositAsync(amount);
    }
}

/// <summary>Exercise 18/c – using the step decorator: there is no Step.RunAsync in the test, yet it is split into steps.</summary>
[TestFixture]
[Category("Exercise18")]
public class Ex18c_StepDecoratorTests : TracedTestBase
{
    [Test]
    public async Task Ex18c_1_LoginAndDepositWithDecorator()
    {
        var bank = StepProxy<IBankActions>.Decorate(new BankActions(Page), Context);
        var amount = Config.RandomAmount();

        await bank.LoginAsync(Config.Username, Config.Password);  // → "Step: Login (...)"
        var accountPage = await bank.DepositAsync(amount);         // → "Step: Deposit (...)"

        await Expect(accountPage.TransactionTable).ToContainTextAsync(Config.ToDollar(amount));
    }
}
