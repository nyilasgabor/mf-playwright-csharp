namespace PlaywrightAdvanced.Fixtures;

/// <summary>The user to log in with.</summary>
public record User(string Name, string Password);

/// <summary>
/// Exercise 13 – option fixture, parameterized login.
///
/// The username and password are passed to the fixture in a virtual property (User).
/// Its default value comes from the configuration, but it can be overridden at test class level:
///  - with an override in a derived class, or
///  - with [TestFixture(...)] arguments (see Exercise13).
/// </summary>
public abstract class UserFixture : PageTest
{
    protected virtual User User => new(Config.Username, Config.Password);

    protected MainPage MainPage { get; private set; } = null!;

    [SetUp]
    public async Task LoginWithFixtureUserAsync()
    {
        TestContext.Progress.WriteLine($"Logging in as: {User.Name}");
        var loginPage = new LoginPage(Page);
        await loginPage.NavigateAsync();
        MainPage = await loginPage.LoginAsync(User.Name, User.Password);
        await Expect(MainPage.WelcomeText).ToBeVisibleAsync();
    }
}
