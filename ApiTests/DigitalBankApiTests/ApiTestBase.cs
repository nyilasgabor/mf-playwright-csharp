using System.Text.Json;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace DigitalBankApiTests;

public abstract class ApiTestBase : PlaywrightTest
{
    // ---- Futtatási paraméterek (test.runsettings) ----
    protected static string BaseUrl =>
        TestContext.Parameters.Get("baseUrl", "https://eng.digitalbank.masterfield.hu/bank/");
    protected static string UserName => Param("userName");
    protected static string UserPassword => Param("userPassword");
    protected static string User2Name => Param("user2Name");
    protected static string User2Password => Param("user2Password");

    protected static string AdminName => Param("adminName");
    protected static string AdminPassword => Param("adminPassword");

    private static string Param(string name) =>
        TestContext.Parameters.Get(name)
        ?? throw new InvalidOperationException(
            $"Hiányzó futtatási paraméter: '{name}'. Nézd meg a test.runsettings fájlt.");

    // ---- Kontextusok ----
    protected IAPIRequestContext Anonymous = null!;
    private readonly List<IAPIRequestContext> _contexts = new();

    [SetUp]
    public async Task CreateAnonymousContext() => Anonymous = await NewContextAsync();

    [TearDown]
    public async Task DisposeContexts()
    {
        foreach (var context in _contexts)
            await context.DisposeAsync();
        _contexts.Clear();
    }

    protected async Task<IAPIRequestContext> NewContextAsync(string? token = null)
    {
        var headers = new Dictionary<string, string>();
        if (token is not null)
            headers["Authorization"] = $"Bearer {token}";

        var context = await Playwright.APIRequest.NewContextAsync(new()
        {
            BaseURL = BaseUrl,           // ".../bank/" – a relatív utak perjel nélkül!
            ExtraHTTPHeaders = headers
        });
        _contexts.Add(context);
        return context;
    }

    // ---- Hitelesítés ----
    protected async Task<string> GetTokenAsync(string user, string password)
    {
        var response = await Anonymous.PostAsync("api/v1/auth", new()
        {
            Params = new Dictionary<string, object> { ["username"] = user, ["password"] = password }
        });
        Assert.That(response.Status, Is.EqualTo(200), $"Sikertelen bejelentkezés: {user}");
        return (await JsonOf(response)).GetProperty("authToken").GetString()!;
    }

    protected async Task<IAPIRequestContext> LoginAsync(string user, string password) =>
        await NewContextAsync(await GetTokenAsync(user, password));

    // ---- Válaszok ----
    protected static async Task<JsonElement> JsonOf(IAPIResponse response)
    {
        var json = await response.JsonAsync();
        Assert.That(json, Is.Not.Null, "A válasz nem JSON.");
        return json!.Value;
    }

    // ---- Segédfüggvények a 3–5. szinthez ----
    protected static string UniqueName(string prefix) =>
        $"{prefix} {Guid.NewGuid().ToString("N")[..8]}";   // max. 40 karakter

    protected static async Task<IAPIResponse> PostAccountAsync(IAPIRequestContext api,
        string name, string typeCode, decimal deposit, string ownerType = "IND") =>
        await api.PostAsync("api/v1/user/account", new()
        {
            DataObject = new
            {
                accountName = name,
                accountTypeCode = typeCode,
                openingDeposit = deposit,
                ownerTypeCode = ownerType
            }
        });

    protected static async Task<long> CreateAccountAsync(IAPIRequestContext api,
        string typeCode = "SCK", decimal deposit = 100m, string? name = null)
    {
        var response = await PostAccountAsync(api, name ?? UniqueName(typeCode), typeCode, deposit);
        Assert.That(response.Status, Is.EqualTo(200), await response.TextAsync());
        return (await JsonOf(response)).GetProperty("id").GetInt64();
    }

    protected static async Task<decimal> GetBalanceAsync(IAPIRequestContext api, long accountId)
    {
        var response = await api.GetAsync($"api/v1/account/{accountId}");
        Assert.That(response.Status, Is.EqualTo(200), await response.TextAsync());
        return (await JsonOf(response)).GetProperty("currentBalance").GetDecimal();
    }

    protected static async Task<IAPIResponse> PostTransactionAsync(IAPIRequestContext api,
        long accountId, decimal amount, string typeCode, string description, string? action = null)
    {
        var options = new APIRequestContextOptions
        {
            DataObject = new { amount, description, transactionTypeCode = typeCode }
        };
        if (action is not null)
            options.Params = new Dictionary<string, object> { ["action"] = action };
        return await api.PostAsync($"api/v1/account/{accountId}/transaction", options);
    }

    protected static object NewUserPayload(string email, string password) => new
    {
        title = "Mr.", firstName = "Teszt", lastName = "Elek", gender = "M",
        dob = "01/15/1990", ssn = RandomSsn(), emailAddress = email, password,
        address = "Fő utca 1.", locality = "Szeged", region = "CS", postalCode = "6772",
        country = "HU", homePhone = "+36-62-123-456", mobilePhone = "+36-30-123-4567", workPhone = ""
    };

    protected static string UniqueEmail() => $"teszt.{Guid.NewGuid().ToString("N")[..12]}@example.com";

    private static string RandomSsn() =>
        $"{Random.Shared.Next(100, 999)}-{Random.Shared.Next(10, 99)}-{Random.Shared.Next(1000, 9999)}";
}
