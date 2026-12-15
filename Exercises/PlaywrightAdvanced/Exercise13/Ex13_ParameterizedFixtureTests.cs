using PlaywrightAdvanced.Fixtures;

namespace PlaywrightAdvanced.Exercise13;

/// <summary>
/// Exercise 13 – parameterizing tests with a fixture.
///
/// The login is done by <see cref="UserFixture"/>; the username and password are passed in the
/// fixture (virtual property). The [TestFixture] attributes show how the user can be changed at
/// test class level:
///  - [TestFixture] without arguments: the default user of the fixture,
///  - [TestFixture("jsmith", "Demo123!")]: the test class overrides the value of the fixture.
/// (A third option: the DBANK_USER / DBANK_PASSWORD environment variables.)
/// </summary>
[TestFixture]
[TestFixture("jsmith", "Demo123!")]
[Category("Exercise13")]
public class Ex13_ParameterizedFixtureTests : UserFixture
{
    private readonly User? _overriddenUser;

    public Ex13_ParameterizedFixtureTests() { }

    public Ex13_ParameterizedFixtureTests(string name, string password) =>
        _overriddenUser = new User(name, password);

    // overriding the fixture option (if [TestFixture] provided arguments)
    protected override User User => _overriddenUser ?? base.User;

    [Test]
    public async Task Ex13_1_OpenDepositPage()
    {
        var depositPage = await MainPage.OpenDepositAsync();

        await Expect(depositPage.PageTitle).ToHaveTextAsync("Deposit");
        await Expect(depositPage.Account).ToBeEnabledAsync();
    }
}
