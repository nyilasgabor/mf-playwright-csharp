using PlaywrightAdvanced.Fixtures;

namespace PlaywrightAdvanced.Exercise24;

/// <summary>
/// Exercise 24 – using the custom matcher: login (custom fixture), then checking the titles of the left menu.
/// </summary>
[TestFixture]
[Category("Exercise24")]
public class Ex24_CustomMatcherTests : LoggedInTest
{
    [Test]
    public async Task Ex24_1_CheckLeftMenuTitles()
    {
        await MainPage.ToHaveMenuTitlesAsync("Banking Accounts", "Transactions / Transfers");
    }
}
