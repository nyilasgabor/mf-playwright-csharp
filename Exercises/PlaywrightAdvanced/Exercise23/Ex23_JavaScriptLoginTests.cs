namespace PlaywrightAdvanced.Exercise23;

/// <summary>
/// Exercise 23 – running JavaScript in the browser: logging in with JS commands only.
///
/// Page.EvaluateAsync: the script runs in the context of the web page (as if typed into the browser console).
/// Arguments can be passed from C# (here: username and password), and the result can be returned
/// typed (EvaluateAsync&lt;T&gt;). Locator.EvaluateAsync: the script runs on the element.
/// </summary>
[TestFixture]
[Category("Exercise23")]
public class Ex23_JavaScriptLoginTests : PageTest
{
    [Test]
    public async Task Ex23_1_LoginWithJavaScript()
    {
        await Page.GotoAsync(Config.LoginUrl);

        // 1. filling in the fields with JS, using C# arguments
        await Page.EvaluateAsync(@"([username, password]) => {
            document.querySelector('#username').value = username;
            document.querySelector('#password').value = password;
        }", new[] { Config.Username, Config.Password });

        // check: Locator.EvaluateAsync – the script runs on the element, the result comes back to C#
        var typedName = await Page.Locator("#username").EvaluateAsync<string>("el => el.value");
        Assert.That(typedName, Is.EqualTo(Config.Username));

        // 2. pressing "Sign in" from JS (the cookie dialog does not interfere, as there is no mouse click)
        await Page.EvaluateAsync("() => document.querySelector('#submit').click()");
        await Page.WaitForURLAsync(new Regex("/bank/home"));

        // 3. querying the result with JS
        var title = await Page.EvaluateAsync<string>("() => document.title");
        var welcome = await Page.EvaluateAsync<string?>(
            "() => document.querySelector('ol.breadcrumb li.active')?.textContent.trim()");

        Assert.Multiple(() =>
        {
            Assert.That(title, Is.EqualTo("Digital Bank"));
            Assert.That(welcome, Does.StartWith("Welcome"));
        });
    }
}
