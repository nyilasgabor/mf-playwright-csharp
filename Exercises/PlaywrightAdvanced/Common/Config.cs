using System.Globalization;

namespace PlaywrightAdvanced.Common;

/// <summary>
/// Shared configuration: URLs, test user, launch options.
/// The username/password can be overridden with environment variables (DBANK_USER, DBANK_PASSWORD).
/// </summary>
public static class Config
{
    public const string BankUrl = "https://eng.digitalbank.masterfield.hu/bank";
    public const string LoginUrl = BankUrl + "/login";
    public const string HomeUrl = BankUrl + "/home";
    public const string SignupUrl = BankUrl + "/signup";
    public const string IssueReportUrl = "https://testautomation.masterfield.hu/issuereportform/Hibabejelento.html";

    public static string Username =>
        Environment.GetEnvironmentVariable("DBANK_USER") ?? "jsmith";

    public static string Password =>
        Environment.GetEnvironmentVariable("DBANK_PASSWORD") ?? "Demo123!";

    /// <summary>Folder of the saved sessions (storage state files) in the output directory.</summary>
    public static string AuthFolder
    {
        get
        {
            var folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "auth");
            Directory.CreateDirectory(folder);
            return folder;
        }
    }

    /// <summary>
    /// Launch options for tests that start the browser themselves (instead of using the PageTest fixture).
    /// Set the HEADED=1 environment variable to run them in headed mode.
    /// </summary>
    public static BrowserTypeLaunchOptions LaunchOptions()
    {
        var headed = Environment.GetEnvironmentVariable("HEADED") == "1";
        return new BrowserTypeLaunchOptions { Headless = !headed, SlowMo = headed ? 300 : 0 };
    }

    /// <summary>A unique deposit amount, so that it can be found reliably in the transaction list.</summary>
    public static decimal RandomAmount() =>
        Math.Round(10 + (decimal)Random.Shared.NextDouble() * 90, 2);

    /// <summary>The amount as shown in the DBank transaction table (e.g. $12.34).</summary>
    public static string ToDollar(decimal amount) =>
        "$" + amount.ToString("0.00", CultureInfo.InvariantCulture);
}
