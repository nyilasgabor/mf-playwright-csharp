namespace PlaywrightTests;
using Microsoft.Playwright.NUnit;
using Microsoft.Playwright;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class Tests : PageTest
{
    [SetUp]
    public async Task SetUp()
    {
        await Context.Tracing.StartAsync(new()
        {
            Title = $"{TestContext.CurrentContext.Test.ClassName}.{TestContext.CurrentContext.Test.Name}",
            Screenshots = true,   // képernyőképek a lépésekről (idővonal / filmstrip)
            Snapshots = true,     // DOM-snapshotok minden akció előtt/után – ez adja a "time travel"-t
            Sources = true        // a teszt forráskódja is bekerül, látszik, melyik sor futott
        });
    }

    [Test]
    public async Task LoginTest()
    {
        await Page.GotoAsync("https://eng.digitalbank.masterfield.hu/bank/login");
        
        var okButton =  Page.GetByRole(AriaRole.Button, new() { Name = "OK", Exact = true });
        var userNameTextBox = Page.GetByRole(AriaRole.Textbox, new() { Name = "Enter User Name" });
        var passwordTextBox = Page.GetByRole(AriaRole.Textbox, new() { Name = "Enter Password" });
        
        await okButton.ClickAsync();
        await userNameTextBox.FillAsync("jsmith");
        await passwordTextBox.FillAsync("Demo123!");
        await Page.PauseAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Sign in" }).ClickAsync();
    }

    [TearDown]
    public async Task TearDown()
    {
        await Context.Tracing.StopAsync(new()
        {
            Path = "trace.zip"
        });
    }

}