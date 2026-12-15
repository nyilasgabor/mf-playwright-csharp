using System.Runtime.CompilerServices;

namespace PlaywrightAdvanced.Common;

/// <summary>
/// Snapshot helpers (exercises 25–26).
///
/// .NET has no built-in toMatchSnapshot / toHaveScreenshot, so we follow how Playwright works:
///  - the expected value is stored in a __snapshots__ folder next to the TEST FILE,
///  - on the first run (or with UPDATE_SNAPSHOTS=1 – TS: --update-snapshots) the actual value becomes
///    the expected one and the test ends with a warning,
///  - on later runs the values are compared.
/// </summary>
public static class Snapshot
{
    public static bool Update => Environment.GetEnvironmentVariable("UPDATE_SNAPSHOTS") == "1";

    public static string Folder(string testFile) =>
        Path.Combine(Path.GetDirectoryName(testFile)!, "__snapshots__");

    /// <summary>Compares a text (e.g. JSON) snapshot.</summary>
    public static void MatchesText(string actual, string name, [CallerFilePath] string testFile = "")
    {
        var path = Path.Combine(Folder(testFile), name);
        actual = actual.ReplaceLineEndings("\n");

        if (!File.Exists(path) || Update)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, actual);
            Assert.Warn($"Snapshot written: {path}");
            return;
        }

        var expected = File.ReadAllText(path).ReplaceLineEndings("\n");
        Assert.That(actual, Is.EqualTo(expected), $"The actual value differs from the snapshot: {path}");
    }
}
