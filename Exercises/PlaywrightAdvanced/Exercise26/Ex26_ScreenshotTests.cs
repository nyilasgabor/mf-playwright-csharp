namespace PlaywrightAdvanced.Exercise26;

/// <summary>
/// Exercise 26 – screenshot testing on the registration page.
///  a) full-page screenshot with ScreenshotAsync, masking one field (SSN);
///  b) screenshot comparison (the counterpart of toHaveScreenshot) – the reference image goes to the
///     __snapshots__ folder next to the test file.
/// </summary>
[TestFixture]
[Category("Exercise26")]
public class Ex26_ScreenshotTests : PageTest
{
    // a fixed viewport, so that the images are comparable
    public override BrowserNewContextOptions ContextOptions() =>
        new() { ViewportSize = new() { Width = 1280, Height = 900 }, Locale = "en-US" };

    [SetUp]
    public async Task OpenRegistrationPageAsync()
    {
        await Page.GotoAsync(Config.SignupUrl);
        await CookieBanner.AcceptIfVisibleAsync(Page);
        await Expect(Page.Locator("#firstName")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Ex26a_1_FullPageScreenshotWithMask()
    {
        await Page.Locator("#ssn").FillAsync("123-45-6789"); // sensitive data → masked

        var path = Path.Combine(TestContext.CurrentContext.WorkDirectory, "screenshots", "registration-masked.png");
        var image = await Page.ScreenshotAsync(new()
        {
            Path = path,                                  // without it the image is not saved to a file
            FullPage = true,                              // the full page, not only the visible part
            Mask = new[] { Page.Locator("#ssn") },        // the field to mask
            MaskColor = "#FF00FF"
        });
        TestContext.AddTestAttachment(path, "Registration page (SSN masked)");

        Assert.Multiple(() =>
        {
            Assert.That(File.Exists(path), Is.True);
            Assert.That(image, Has.Length.GreaterThan(0));
        });
    }

    [Test]
    public async Task Ex26b_1_CompareScreenshot()
    {
        await ScreenshotAssert.ToHaveScreenshotAsync(Page, "registration-page.png",
            new() { FullPage = true },
            maxDiffPixelRatio: 0.01);
    }
}
