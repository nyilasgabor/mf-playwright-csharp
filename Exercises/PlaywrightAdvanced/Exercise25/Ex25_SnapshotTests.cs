using System.Text.Encodings.Web;
using System.Text.Json;

namespace PlaywrightAdvanced.Exercise25;

/// <summary>
/// Exercise 25 – snapshot testing: the properties of the fields of the registration page.
///
/// For every field we record its label, whether it is required, and its helper text
/// (the &lt;small&gt; element below the field). The result is serialized to JSON and compared with
/// the stored snapshot (__snapshots__/registration-form.json).
/// The snapshot is created on the first run; to update it: $env:UPDATE_SNAPSHOTS=1; dotnet test ...
/// </summary>
[TestFixture]
[Category("Exercise25")]
public class Ex25_SnapshotTests : PageTest
{
    public record FieldInfo(string Label, string Id, bool Required, string? HelperText);

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    [Test]
    public async Task Ex25_1_CheckRegistrationFormFields()
    {
        await Page.GotoAsync(Config.SignupUrl);
        await Expect(Page.Locator("form")).ToBeVisibleAsync();

        var fields = new List<FieldInfo>();
        var groups = Page.Locator("form .form-group");

        foreach (var group in await groups.AllAsync())
        {
            var control = group.Locator("input:not([type=hidden]), select").First;
            if (await control.CountAsync() == 0)
                continue;

            // TextContent: the text as written in the HTML (InnerText would be upper case because of the CSS)
            var label = (await group.Locator("label").First.TextContentAsync() ?? "").Trim();
            var id = await control.GetAttributeAsync("id") ?? "";
            var required = await control.GetAttributeAsync("required") is not null;
            var helper = group.Locator("small");
            var helperText = await helper.CountAsync() > 0 ? (await helper.TextContentAsync() ?? "").Trim() : null;

            fields.Add(new FieldInfo(label, id, required, helperText));
        }

        Assert.That(fields, Is.Not.Empty, "No fields found on the registration form");
        Snapshot.MatchesText(JsonSerializer.Serialize(fields, JsonOptions), "registration-form.json");
    }
}
