using System.Diagnostics;

namespace PlaywrightAdvanced.Exercise24;

/// <summary>
/// Exercise 24 – a custom matcher.
///
/// .NET has no expect.extend(): a custom matcher is an awaitable extension method defined in a
/// static class. Like the built-in Expect(...) assertions, it keeps retrying until the condition
/// is met or the timeout expires (auto-retrying), and on failure it prints both the expected
/// and the actual value.
/// </summary>
public static class MainPageAssertions
{
    /// <summary>
    /// Checks that exactly the given titles appear in the left side menu, in the given order.
    /// The CSS turns the titles upper case, so the comparison is case-insensitive.
    /// </summary>
    public static async Task ToHaveMenuTitlesAsync(this MainPage mainPage, params string[] expectedTitles)
    {
        await ToHaveMenuTitlesAsync(mainPage, TimeSpan.FromSeconds(5), expectedTitles);
    }

    public static async Task ToHaveMenuTitlesAsync(this MainPage mainPage, TimeSpan timeout, params string[] expectedTitles)
    {
        var stopwatch = Stopwatch.StartNew();
        IReadOnlyList<string> actual;

        while (true)
        {
            actual = (await mainPage.MenuTitles.AllInnerTextsAsync())
                .Select(t => t.Trim())
                .Where(t => t.Length > 0)
                .ToList();

            if (actual.SequenceEqual(expectedTitles, StringComparer.OrdinalIgnoreCase))
                return; // the "pass" branch of the matcher

            if (stopwatch.Elapsed > timeout)
                break;
            await Task.Delay(100);
        }

        // the "fail" branch of the matcher: a descriptive message with the expected and actual values
        throw new AssertionException(
            $"ToHaveMenuTitles: the titles of the left menu do not match (after {timeout.TotalSeconds} s){Environment.NewLine}" +
            $"  Expected: [{string.Join(", ", expectedTitles)}]{Environment.NewLine}" +
            $"  Actual:   [{string.Join(", ", actual)}]");
    }
}
