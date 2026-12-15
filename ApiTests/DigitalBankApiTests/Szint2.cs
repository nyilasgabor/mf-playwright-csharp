using System.Text.Json;
using Microsoft.Playwright;
using NUnit.Framework;

namespace DigitalBankApiTests;

[TestFixture]
public class Szint2_LekerdezesTests : ApiTestBase
{
    private IAPIRequestContext _api = null!;

    [SetUp]
    public async Task Login() => _api = await LoginAsync(UserName, UserPassword);

    [Test] // F7
    public async Task F7_SajatFelhasznalo_AdataiHelyesek()
    {
        var response = await _api.GetAsync("api/v1/user");

        Assert.That(response.Status, Is.EqualTo(200));
        var user = await JsonOf(response);
        Assert.Multiple(() =>
        {
            Assert.That(user.GetProperty("username").GetString(), Is.EqualTo(UserName).IgnoreCase);
            Assert.That(user.GetProperty("enabled").GetBoolean(), Is.True);
            Assert.That(user.TryGetProperty("password", out _), Is.False, "A jelszó nem szerepelhet a válaszban!");
        });
    }

    [Test] // F8
    public async Task F8_Profil_KotelezoMezokEsDatumformatum()
    {
        var response = await _api.GetAsync("api/v1/user/profile");

        Assert.That(response.Status, Is.EqualTo(200));
        var profile = await JsonOf(response);
        Assert.Multiple(() =>
        {
            Assert.That(profile.GetProperty("emailAddress").GetString(), Is.EqualTo(UserName).IgnoreCase);
            Assert.That(profile.GetProperty("firstName").GetString(), Is.Not.Null.And.Not.Empty);
            Assert.That(profile.GetProperty("lastName").GetString(), Is.Not.Null.And.Not.Empty);
            Assert.That(profile.GetProperty("dob").GetString(), Does.Match(@"^\d{2}/\d{2}/\d{4}$"));
        });
    }

    [Test] // F9
    public async Task F9_Szerepkorok_NormalFelhasznalo()
    {
        var response = await _api.GetAsync("api/v1/user/role");

        Assert.That(response.Status, Is.EqualTo(200));
        var roles = (await JsonOf(response)).EnumerateArray()
            .Select(r => r.GetProperty("authority").GetString()!)
            .ToList();
        Assert.That(roles, Does.Contain("ROLE_USER"));
        Assert.That(roles, Does.Contain("ROLE_API"));
        Assert.That(roles, Does.Not.Contain("ROLE_ADMIN"));
    }

    [Test] // F10
    public async Task F10_SajatSzamlak_ListaSzerkezete()
    {
        var response = await _api.GetAsync("api/v1/user/account");

        Assert.That(response.Status, Is.EqualTo(200));
        Assert.That(response.Headers["content-type"], Does.Contain("application/json"));

        var accounts = await JsonOf(response);
        Assert.That(accounts.ValueKind, Is.EqualTo(JsonValueKind.Array));
        Assert.That(accounts.GetArrayLength(), Is.GreaterThan(0),
            "Üres listán az ellenőrzés semmit nem bizonyítana.");

        foreach (var account in accounts.EnumerateArray())
        {
            Assert.Multiple(() =>
            {
                Assert.That(account.GetProperty("id").GetInt64(), Is.GreaterThan(0));
                Assert.That(account.GetProperty("name").GetString(), Is.Not.Null.And.Not.Empty);
                Assert.That(account.GetProperty("currentBalance").ValueKind, Is.EqualTo(JsonValueKind.Number));
                Assert.That(account.GetProperty("accountType").GetProperty("code").GetString(),
                    Is.Not.Null.And.Not.Empty);
            });
        }
    }
}
