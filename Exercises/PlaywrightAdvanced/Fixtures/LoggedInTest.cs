namespace PlaywrightAdvanced.Fixtures;

/// <summary>
/// Exercise 12/b – the custom fixture in a separate file (Fixtures folder), so any test class
/// can reuse it simply by deriving from this base class.
/// The tests receive the main page reached after login through the <see cref="MainPage"/> property.
/// </summary>
public abstract class LoggedInTest : PageTest
{
    protected MainPage MainPage { get; private set; } = null!;

    [SetUp]
    public async Task LoginAsync()
    {
        var loginPage = new LoginPage(Page);
        await loginPage.NavigateAsync();
        MainPage = await loginPage.LoginAsync(Config.Username, Config.Password);
        await Expect(MainPage.WelcomeText).ToBeVisibleAsync();
    }
}
