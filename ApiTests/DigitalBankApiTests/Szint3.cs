using Microsoft.Playwright;
using NUnit.Framework;

namespace DigitalBankApiTests;

[TestFixture]
public class Szint3_IrasTests : ApiTestBase
{
    private IAPIRequestContext _api = null!;

    [SetUp]
    public async Task Login() => _api = await LoginAsync(UserName, UserPassword);

    [Test] // F11
    public async Task F11_Szamlanyitas_Sikeres()
    {
        var name = UniqueName("F11");

        var response = await PostAccountAsync(_api, name, "SCK", 100m);

        Assert.That(response.Status, Is.EqualTo(200)); // nem 201!
        var account = await JsonOf(response);
        Assert.Multiple(() =>
        {
            Assert.That(account.GetProperty("id").GetInt64(), Is.GreaterThan(0));
            Assert.That(account.GetProperty("name").GetString(), Is.EqualTo(name));
            Assert.That(account.GetProperty("accountType").GetProperty("code").GetString(), Is.EqualTo("SCK"));
            Assert.That(account.GetProperty("ownershipType").GetProperty("code").GetString(), Is.EqualTo("IND"));
            Assert.That(account.GetProperty("openingBalance").GetDecimal(), Is.EqualTo(100m));
        });
    }

    [Test] // F12
    public async Task F12_Szamla_LekeresEsAtnevezes()
    {
        var originalName = UniqueName("F12");
        var id = await CreateAccountAsync(_api, name: originalName);

        var get = await _api.GetAsync($"api/v1/account/{id}");
        Assert.That((await JsonOf(get)).GetProperty("name").GetString(), Is.EqualTo(originalName));

        var newName = UniqueName("F12-uj");
        var put = await _api.PutAsync($"api/v1/account/{id}", new()
        {
            Params = new Dictionary<string, object> { ["newName"] = newName }
        });
        Assert.That(put.Status, Is.EqualTo(200));
        Assert.That((await JsonOf(put)).GetProperty("name").GetString(), Is.EqualTo(newName));

        var getAgain = await _api.GetAsync($"api/v1/account/{id}");
        Assert.That((await JsonOf(getAgain)).GetProperty("name").GetString(), Is.EqualTo(newName),
            "Az új névnek tartósan el kell mentődnie.");
    }

    [Test] // F13
    public async Task F13_BefizetesEsKivet_EgyenlegetModosit()
    {
        var id = await CreateAccountAsync(_api);
        var start = await GetBalanceAsync(_api, id);

        var deposit = await PostTransactionAsync(_api, id, 50m, "DPT", "F13 befizetés");
        Assert.That(deposit.Status, Is.EqualTo(200), await deposit.TextAsync());
        Assert.That(await GetBalanceAsync(_api, id), Is.EqualTo(start + 50m));

        var withdrawal = await PostTransactionAsync(_api, id, 30m, "WTH", "F13 kivét");
        Assert.That(withdrawal.Status, Is.EqualTo(200), await withdrawal.TextAsync());
        Assert.That(await GetBalanceAsync(_api, id), Is.EqualTo(start + 20m));
    }

    [Test] // F14
    public async Task F14_Atutalas_KetSajatSzamlaKozott()
    {
        var from = await CreateAccountAsync(_api, "SCK", 200m);
        var to = await CreateAccountAsync(_api, "SAV", 100m);
        var fromBefore = await GetBalanceAsync(_api, from);
        var toBefore = await GetBalanceAsync(_api, to);

        var response = await _api.PostAsync($"api/v1/account/{from}/transfer", new()
        {
            DataObject = new { toAccountId = to, amount = 40m }
        });

        Assert.That(response.Status, Is.EqualTo(200), await response.TextAsync());
        Assert.That(await GetBalanceAsync(_api, from), Is.EqualTo(fromBefore - 40m));
        Assert.That(await GetBalanceAsync(_api, to), Is.EqualTo(toBefore + 40m));
    }

    [Test] // F15 a)
    public async Task F15a_Tranzakciolista_TartalmazzaABefizetest()
    {
        var id = await CreateAccountAsync(_api);
        var description = UniqueName("F15");
        var post = await PostTransactionAsync(_api, id, 25m, "DPT", description);
        Assert.That(post.Status, Is.EqualTo(200));

        var response = await _api.GetAsync($"api/v1/account/{id}/transaction");

        Assert.That(response.Status, Is.EqualTo(200));
        var match = (await JsonOf(response)).EnumerateArray()
            .Where(t => t.GetProperty("description").GetString() == description)
            .ToList();
        Assert.That(match, Has.Count.EqualTo(1), "Pontosan egy ilyen tranzakciót várunk.");
        Assert.That(match[0].GetProperty("amount").GetDecimal(), Is.EqualTo(25m));
        Assert.That(match[0].GetProperty("transactionType").GetProperty("code").GetString(), Is.EqualTo("DPT"));
    }

    [Test, Category("Hibakereses")] // F15 b) – a helyes viselkedést várja, valószínűleg elbukik
    public async Task F15b_Szamlanyitas_EgyenlegEgyenloANyitobetettel()
    {
        var id = await CreateAccountAsync(_api, "SCK", 100m);

        Assert.That(await GetBalanceAsync(_api, id), Is.EqualTo(100m),
            "100-as nyitás után az egyenlegnek 100-nak kell lennie.");
    }
}
