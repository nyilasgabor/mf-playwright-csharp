using System.Text.Json;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightAdvanced.Exercise27;

/// <summary>
/// Exercise 27 – API test of the Digital Bank REST API (Swagger: /bank/swagger-ui.html).
///  1. authentication: POST /api/v1/auth?username=...&amp;password=... → token,
///  2. GET /api/v1/users with the token (Authorization: Bearer &lt;token&gt;),
///  3. checks: status 200, number of items &gt; 0, the username of the first item is admin@demo.io.
///
/// The PlaywrightTest base class provides only the Playwright instance (no browser is started);
/// the API context is created by Playwright.APIRequest.NewContextAsync().
/// </summary>
[TestFixture]
[Category("Exercise27")]
public class Ex27_ApiTests : PlaywrightTest
{
    private const string AdminUser = "admin@demo.io";
    private const string AdminPassword = "Demo123!";

    private IAPIRequestContext _request = null!;

    [SetUp]
    public async Task CreateApiContextAsync()
    {
        _request = await Playwright.APIRequest.NewContextAsync(new()
        {
            BaseURL = Config.BankUrl + "/",
            IgnoreHTTPSErrors = true,
            ExtraHTTPHeaders = new Dictionary<string, string> { ["Accept"] = "application/json" }
        });
    }

    [TearDown]
    public async Task DisposeApiContextAsync() => await _request.DisposeAsync();

    private async Task<string> GetTokenAsync()
    {
        var response = await _request.PostAsync("api/v1/auth", new()
        {
            Params = new Dictionary<string, object>
            {
                ["username"] = AdminUser,
                ["password"] = AdminPassword
            }
        });
        await Expect(response).ToBeOKAsync();

        var json = await response.JsonAsync();
        Assert.That(json.HasValue, Is.True, "The authentication response is not JSON");
        Assert.That(json!.Value.TryGetProperty("authToken", out var token), Is.True,
            $"No authToken in the response: {json.Value}");
        return token.GetString()!;
    }

    [Test]
    public async Task Ex27_1_GetAllUsers()
    {
        var token = await GetTokenAsync();

        var response = await _request.GetAsync("api/v1/users", new()
        {
            Headers = new Dictionary<string, string> { ["Authorization"] = $"Bearer {token}" }
        });

        // status code 200 (Expect(...).ToBeOKAsync() accepts the whole 2xx range)
        Assert.That(response.Status, Is.EqualTo(200));
        await Expect(response).ToBeOKAsync();

        var users = (await response.JsonAsync())!.Value;
        Assert.That(users.ValueKind, Is.EqualTo(JsonValueKind.Array));

        Assert.Multiple(() =>
        {
            Assert.That(users.GetArrayLength(), Is.GreaterThan(0), "The list of users is empty");
            Assert.That(users[0].GetProperty("username").GetString(), Is.EqualTo(AdminUser));
        });
    }
}
