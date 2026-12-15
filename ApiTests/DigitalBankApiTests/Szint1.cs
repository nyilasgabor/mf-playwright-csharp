using System.Text.Json;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace DigitalBankApiTests;

[TestFixture]
public class Szint1_AlapokTests : PlaywrightTest
{
    private static string BaseUrl => TestContext.Parameters.Get("baseUrl")!;
    private static string UserName => TestContext.Parameters.Get("userName")!;
    private static string UserPassword => TestContext.Parameters.Get("userPassword")!;

    private IAPIRequestContext _api = null!;

    [SetUp]
    public async Task SetUp()
    {
        _api = await Playwright.APIRequest.NewContextAsync(new()
        {
            BaseURL = BaseUrl
        });
    }

    [TearDown]
    public async Task TearDown() => await _api.DisposeAsync();

    [Test] // F1
    public async Task F1_Health_AlkalmazasElerheto()
    {
        var response = await _api.GetAsync("api/v1/health");

        await Expect(response).ToBeOKAsync();
        Assert.That(response.Status, Is.EqualTo(200));
        Assert.That(await response.TextAsync(), Does.Contain("Application Available"));
    }

    [Test] // F2
    public async Task F2_Auth_HelyesAdatokkal_TokentAd()
    {
        var response = await _api.PostAsync("api/v1/auth", new()
        {
            Params = new Dictionary<string, object>
            {
                ["username"] = UserName,
                ["password"] = UserPassword
            }
        });

        Assert.That(response.Status, Is.EqualTo(200));

        JsonElement? json = await response.JsonAsync();
        Assert.That(json, Is.Not.Null, "A válasz nem JSON.");
        var token = json!.Value.GetProperty("authToken").GetString();

        Assert.That(token, Is.Not.Null.And.Not.Empty);
        Assert.That(token!.Split('.'), Has.Length.EqualTo(3), "JWT: header.payload.signature");
    }

    [Test] // F3
    public async Task F3_Auth_HibasJelszoval_Elutasit()
    {
        var response = await _api.PostAsync("api/v1/auth", new()
        {
            Params = new Dictionary<string, object>
            {
                ["username"] = UserName,
                ["password"] = "RosszJelszo123"
            }
        });

        Assert.That(response.Ok, Is.False);
        // A Swagger 401-et dokumentál, a szerver 400-at ad.
        Assert.That(response.Status, Is.EqualTo(400));
        Assert.That(await response.TextAsync(), Does.Not.Contain("authToken"));
    }

    [TestCase(true, false, TestName = "F4_Auth_HianyzoJelszo")]
    [TestCase(false, true, TestName = "F4_Auth_HianyzoFelhasznalonev")]
    public async Task F4_Auth_HianyzoParameterrel_400(bool withUser, bool withPassword)
    {
        var parameters = new Dictionary<string, object>();
        if (withUser) parameters["username"] = UserName;
        if (withPassword) parameters["password"] = UserPassword;

        var response = await _api.PostAsync("api/v1/auth", new() { Params = parameters });

        Assert.That(response.Status, Is.EqualTo(400));
    }

    [Test] // F5 a)
    public async Task F5a_VedettVegpont_TokenNelkul_Elutasit()
    {
        var response = await _api.GetAsync("api/v1/user");

        Assert.That(response.Ok, Is.False);
        Assert.That(response.Status, Is.EqualTo(403));
    }

    [Test] // F5 b)
    public async Task F5b_VedettVegpont_HamisTokennel_Elutasit()
    {
        // Saját kontextus kell, mert a fejléc a kontextushoz tartozik.
        var fakeTokenApi = await Playwright.APIRequest.NewContextAsync(new()
        {
            BaseURL = BaseUrl,
            ExtraHTTPHeaders = new Dictionary<string, string>
            {
                ["Authorization"] = "Bearer ez.nem.token"
            }
        });

        try
        {
            var response = await fakeTokenApi.GetAsync("api/v1/user");

            Assert.That(response.Ok, Is.False);
            Assert.That(response.Status, Is.EqualTo(400)); // "Expired or Invalid Json Web Token"
        }
        finally
        {
            await fakeTokenApi.DisposeAsync();
        }
    }
}

