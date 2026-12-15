using System.Text.Json;
using Microsoft.Playwright;
using NUnit.Framework;

namespace DigitalBankApiTests;

[TestFixture]
public class Szint4_NegativTests : ApiTestBase
{
    private IAPIRequestContext _api = null!;

    [SetUp]
    public async Task Login() => _api = await LoginAsync(UserName, UserPassword);

    // F16
    [TestCase("", "SCK", 100.0, "IND", 400, TestName = "F16_UresNev")]
    [TestCase("Teszt", "XYZ", 100.0, "IND", 400, TestName = "F16_IsmeretlenTipus")]
    [TestCase("Teszt", "SCK", -10.0, "IND", 400, TestName = "F16_NegativBetet")]
    [TestCase("Teszt", "SCK", 100.0, "ABC", 400, TestName = "F16_IsmeretlenTulajdonforma")]
    [TestCase("Teszt", "MMA", 100.0, "IND", 406, TestName = "F16_TulKicsiBetet")]
    public async Task F16_Szamlanyitas_ErvenytelenAdatokkal(
        string name, string typeCode, double deposit, string ownerType, int expectedStatus)
    {
        var response = await PostAccountAsync(_api, name, typeCode, (decimal)deposit, ownerType);

        Assert.That(response.Status, Is.EqualTo(expectedStatus), await response.TextAsync());
        if (expectedStatus == 400)
        {
            var errors = await JsonOf(response);
            Assert.That(errors.ValueKind, Is.EqualTo(JsonValueKind.Array));
            Assert.That(errors.GetArrayLength(), Is.GreaterThan(0));
        }
    }

    // F17
    [TestCase("SCK", 25.00, 200, TestName = "F17_SCK_PontosanMinimum")]
    [TestCase("SCK", 24.99, 406, TestName = "F17_SCK_MinimumAlatt")]
    [TestCase("MMA", 2500.00, 200, TestName = "F17_MMA_PontosanMinimum")]
    [TestCase("MMA", 2499.99, 406, TestName = "F17_MMA_MinimumAlatt")]
    public async Task F17_MinimalisNyitobetet_Hatarertek(string typeCode, double deposit, int expectedStatus)
    {
        var response = await PostAccountAsync(_api, UniqueName("F17"), typeCode, (decimal)deposit);

        Assert.That(response.Status, Is.EqualTo(expectedStatus), await response.TextAsync());
    }

    [Test] // F18
    public async Task F18_Hitelkeret_Hatarertek()
    {
        const decimal overdraftLimit = 25m; // SCK
        var id = await CreateAccountAsync(_api, "SCK", 100m);
        var balance = await GetBalanceAsync(_api, id);

        var tooMuch = await PostTransactionAsync(_api, id, balance + overdraftLimit + 0.01m, "WTH", "F18 túl sok");
        Assert.That(tooMuch.Status, Is.EqualTo(406), await tooMuch.TextAsync());
        Assert.That(await GetBalanceAsync(_api, id), Is.EqualTo(balance), "Elutasított terhelés nem változtathat.");

        var exact = await PostTransactionAsync(_api, id, balance + overdraftLimit, "WTH", "F18 pont a keretig");
        Assert.That(exact.Status, Is.EqualTo(200), await exact.TextAsync());
        // Pontosan -25 lenne; a szerver hitelkeret-díjat is felszámol (OVF), ezért <= -25.
        Assert.That(await GetBalanceAsync(_api, id), Is.LessThanOrEqualTo(-overdraftLimit));
    }

    // F19
    [TestCase("999999999", 404, TestName = "F19_NemLetezoId")]
    [TestCase("-1", 400, TestName = "F19_NegativId")]
    [TestCase("abc", 400, TestName = "F19_NemSzamId")]
    public async Task F19_Szamla_ErvenytelenAzonositoval(string id, int expectedStatus)
    {
        var response = await _api.GetAsync($"api/v1/account/{id}");

        Assert.That(response.Status, Is.EqualTo(expectedStatus));
    }

    // F20 a)
    [TestCase(0.0, TestName = "F20a_NullaOsszeg")]
    [TestCase(-5.0, TestName = "F20a_NegativOsszeg")]
    public async Task F20a_Befizetes_NemPozitivOsszeggel_400(double amount)
    {
        var id = await CreateAccountAsync(_api);

        var response = await PostTransactionAsync(_api, id, (decimal)amount, "DPT", "F20 hibás összeg");

        Assert.That(response.Status, Is.EqualTo(400));
    }

    [Test] // F20 b)
    public async Task F20b_AtmTranzakcio_IranyKotelezo()
    {
        var id = await CreateAccountAsync(_api);
        var balance = await GetBalanceAsync(_api, id);

        var withoutAction = await PostTransactionAsync(_api, id, 10m, "ATM", "F20 irány nélkül");
        Assert.That(withoutAction.Status, Is.EqualTo(406));
        Assert.That(await GetBalanceAsync(_api, id), Is.EqualTo(balance));

        var credit = await PostTransactionAsync(_api, id, 10m, "ATM", "F20 ATM jóváírás", action: "CREDIT");
        Assert.That(credit.Status, Is.EqualTo(200), await credit.TextAsync());
        Assert.That(await GetBalanceAsync(_api, id), Is.EqualTo(balance + 10m));
    }
}
