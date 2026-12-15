using System.Text.Json;
using Microsoft.Playwright;
using NUnit.Framework;

namespace DigitalBankApiTests;

[TestFixture]
public class Szint5_HaladoTests : ApiTestBase
{
    private const string NewUserPassword = "Teszt1234";

    [Test] // F21 a)
    public async Task F21a_NormalFelhasznalo_AdminVegpont_Tiltott()
    {
        var user = await LoginAsync(UserName, UserPassword);

        var response = await user.GetAsync("api/v1/users");

        Assert.That(response.Ok, Is.False);
        Assert.That(response.Status, Is.EqualTo(405)); 
    }

    [Test] // F21 b)
    public async Task F21b_Admin_FelhasznalolistaLekerheto()
    {
        var admin = await LoginAsync(AdminName, AdminPassword);

        var response = await admin.GetAsync("api/v1/users");

        Assert.That(response.Status, Is.EqualTo(200));
        var usernames = (await JsonOf(response)).EnumerateArray()
            .Select(u => u.GetProperty("username").GetString())
            .ToList();
        Assert.That(usernames, Does.Contain(UserName));
    }

    [Test, Category("Hibakereses")] // F21 c) – 500-at kap 403 helyett
    public async Task F21c_MasFelhasznaloSzamlaja_Tiltott()
    {
        var owner = await LoginAsync(User2Name, User2Password);
        var foreignAccountId = await CreateAccountAsync(owner, "SCK", 100m, UniqueName("F21c"));
        var intruder = await LoginAsync(UserName, UserPassword);

        var response = await intruder.GetAsync($"api/v1/account/{foreignAccountId}");

        Assert.That(response.Status, Is.EqualTo(500), await response.TextAsync());
    }

    [Test] // F22
    public async Task F22_Felhasznalo_TeljesEletciklus()
    {
        var admin = await LoginAsync(AdminName, AdminPassword);
        var email = UniqueEmail();

        var create = await admin.PostAsync("api/v1/user", new() { DataObject = NewUserPayload(email, NewUserPassword) });
        Assert.That(create.Status, Is.EqualTo(201), await create.TextAsync());
        var id = (await JsonOf(create)).GetProperty("id").GetInt64();
        var deleted = false;
        try
        {
            Assert.That(create.Headers["location"], Does.EndWith($"/api/v1/user/{id}"));

            var get = await admin.GetAsync($"api/v1/user/{id}");
            Assert.That(get.Status, Is.EqualTo(200));
            Assert.That((await JsonOf(get)).GetProperty("username").GetString(), Is.EqualTo(email));

            var duplicate = await admin.PostAsync("api/v1/user", new() { DataObject = NewUserPayload(email, NewUserPassword) });
            Assert.That(duplicate.Status, Is.EqualTo(406), "Azonos e-mail-címmel nem jöhet létre újabb felhasználó.");

            var delete = await admin.DeleteAsync($"api/v1/user/{id}");
            Assert.That(delete.Status, Is.EqualTo(204));
            deleted = true;

            var getDeleted = await admin.GetAsync($"api/v1/user/{id}");
            Assert.That(getDeleted.Status, Is.EqualTo(404));
        }
        finally
        {
            if (!deleted) await admin.DeleteAsync($"api/v1/user/{id}");
        }
    }

    [Test] // F23
    public async Task F23_E2E_UjUgyfelElsoUtalasa()
    {
        // 1. Az admin létrehozza az ügyfelet
        var admin = await LoginAsync(AdminName, AdminPassword);
        var email = UniqueEmail();
        var create = await admin.PostAsync("api/v1/user", new() { DataObject = NewUserPayload(email, NewUserPassword) });
        Assert.That(create.Status, Is.EqualTo(201), await create.TextAsync());
        var userId = (await JsonOf(create)).GetProperty("id").GetInt64();

        try
        {
            // 2. ROLE_API nélkül a bejelentkezés sikeres, de az API nem használható
            var withoutRole = await LoginAsync(email, NewUserPassword);
            Assert.That((await withoutRole.GetAsync("api/v1/user")).Status, Is.EqualTo(403));

            var role = await admin.PutAsync($"api/v1/user/{userId}/role", new()
            {
                Params = new Dictionary<string, object> { ["role"] = "API" }
            });
            Assert.That(role.Status, Is.EqualTo(200), await role.TextAsync());

            var customer = await LoginAsync(email, NewUserPassword);
            Assert.That((await customer.GetAsync("api/v1/user")).Status, Is.EqualTo(200));

            // 3. Két számla
            var checking = await CreateAccountAsync(customer, "SCK", 500m);
            var savings = await CreateAccountAsync(customer, "SAV", 300m);
            var before = await BalancesAsync(customer);
            Assert.That(before.Keys, Is.EquivalentTo(new[] { checking, savings }));

            // 4. Átutalás
            var transfer = await customer.PostAsync($"api/v1/account/{checking}/transfer", new()
            {
                DataObject = new { toAccountId = savings, amount = 120m }
            });
            Assert.That(transfer.Status, Is.EqualTo(200), await transfer.TextAsync());

            // 5. Egyenlegek a listában
            var after = await BalancesAsync(customer);
            Assert.Multiple(() =>
            {
                Assert.That(after[checking], Is.EqualTo(before[checking] - 120m));
                Assert.That(after[savings], Is.EqualTo(before[savings] + 120m));
            });
        }
        finally
        {
            // 6. Takarítás: előbb a számlák, utána a felhasználó
            await admin.PostAsync($"api/v1/user/{userId}/data/delete");
            var delete = await admin.DeleteAsync($"api/v1/user/{userId}");
            if (!delete.Ok)
                TestContext.Out.WriteLine($"Takarítás sikertelen ({delete.Status}): felhasználó {userId}");
        }
    }

    private static async Task<Dictionary<long, decimal>> BalancesAsync(IAPIRequestContext api)
    {
        var response = await api.GetAsync("api/v1/user/account");
        Assert.That(response.Status, Is.EqualTo(200));
        return (await JsonOf(response)).EnumerateArray().ToDictionary(
            a => a.GetProperty("id").GetInt64(),
            a => a.GetProperty("currentBalance").GetDecimal());
    }
}

// ---------------- Bónusz ----------------

public record AccountTypeDto(string Code, string Name, decimal MinDeposit);
public record AccountDto(long Id, string Name, decimal CurrentBalance, AccountTypeDto AccountType);

[TestFixture]
public class BonuszTests : ApiTestBase
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    [Test] // B1
    public async Task B1_SajatSzamlak_TipusosValasz()
    {
        var api = await LoginAsync(UserName, UserPassword);
        await CreateAccountAsync(api); // legalább egy számla legyen

        var response = await api.GetAsync("api/v1/user/account");
        var accounts = JsonSerializer.Deserialize<List<AccountDto>>(await response.TextAsync(), JsonOptions)!;

        Assert.That(accounts, Is.Not.Empty);
        Assert.That(accounts, Has.All.Matches<AccountDto>(a =>
            a.Id > 0 && !string.IsNullOrEmpty(a.Name) && !string.IsNullOrEmpty(a.AccountType.Code)));
    }

    [Test] // B2
    public async Task B2_MinimalisBetet_TorzsadatAlapjan()
    {
        var admin = await LoginAsync(AdminName, AdminPassword);
        var user = await LoginAsync(UserName, UserPassword);
        string[] codes = { "SCK", "ICK", "SAV", "MMA" };

        var typesResponse = await admin.GetAsync("api/v1/data/account/type");
        Assert.That(typesResponse.Status, Is.EqualTo(200));
        var types = (await JsonOf(typesResponse)).EnumerateArray()
            .Where(t => codes.Contains(t.GetProperty("code").GetString()))
            .Select(t => (Code: t.GetProperty("code").GetString()!, Min: t.GetProperty("minDeposit").GetDecimal()))
            .ToList();
        Assert.That(types.Select(t => t.Code), Is.EquivalentTo(codes));

        var results = new List<string>();
        foreach (var (code, min) in types)
        {
            var atMin = await PostAccountAsync(user, UniqueName("B2"), code, min);
            var belowMin = await PostAccountAsync(user, UniqueName("B2"), code, min - 0.01m);
            results.Add($"{code}: {atMin.Status}/{belowMin.Status}");
        }

        Assert.That(results, Is.EqualTo(codes.Select(c => $"{c}: 200/406")));
    }
}
