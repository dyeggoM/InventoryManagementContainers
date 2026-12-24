using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using IMCAPI.DB;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using IMCAPI.Services;

namespace Testing;

public abstract class ApiTestBase
{
    protected const string SuperadminEmail = "bootstrap@example.test";

    protected const string Password = "AuthTest!Secure123";

    protected const string Csv = "text/csv";

    protected const string Xlsx = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    protected static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    protected ApiFactory Factory { get; private set; } = null!;

    protected HttpClient Client { get; private set; } = null!;

    protected virtual bool SignsInAtStartup => true;

    protected virtual bool FreshApiPerTest => false;

    protected virtual ApiFactory CreateFactory() => new();

    protected IServiceScope PersonaScope()
    {
        var scope = Factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<TenantScope>().SelectSystemTenant(900001);
        return scope;
    }

    protected virtual async Task StartApi()
    {
        Factory = CreateFactory();
        Client = Factory.CreateClient();
        if (SignsInAtStartup) await Authenticate(Client, SuperadminEmail);
    }

    protected virtual void StopApi()
    {
        if (Client is not null) Client.Dispose();
        if (Factory is not null) Factory.Dispose();
        Client = null!;
        Factory = null!;
    }

    [OneTimeSetUp]
    public async Task StartFixture()
    {
        if (!FreshApiPerTest) await StartApi();
    }

    [OneTimeTearDown]
    public void StopFixture()
    {
        if (!FreshApiPerTest) StopApi();
    }

    [SetUp]
    public async Task StartTestApi()
    {
        if (FreshApiPerTest) await StartApi();
    }

    [TearDown]
    public void StopTestApi()
    {
        if (FreshApiPerTest) StopApi();
    }

    protected static async Task Authenticate(HttpClient client, string email, string password = Password)
    {
        var login = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        Assert.That(login.StatusCode, Is.EqualTo(HttpStatusCode.OK),
            $"login as {email}: {await login.Content.ReadAsStringAsync()}");
        var payload = await login.Content.ReadFromJsonAsync<JsonElement>(Json);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", payload.GetProperty("access_token").GetString());
    }

    protected async Task<HttpClient> LoginAs(string email, string password = Password)
    {
        var client = Factory.CreateClient();
        await Authenticate(client, email, password);
        return client;
    }

    protected Task<HttpClient> LoginAsSuperadmin() => LoginAs(SuperadminEmail);

    protected async Task<HttpClient> CreateAccountAndLogin(string email, string role, string password = Password)
    {
        using (var scope = PersonaScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var created = await users.CreateAsync(user, password);
            Assert.That(created.Succeeded, Is.True,
                string.Join("; ", created.Errors.Select(error => error.Description)));
            Assert.That((await users.AddToRoleAsync(user, role)).Succeeded, Is.True);
        }

        return await LoginAs(email, password);
    }

    protected async Task<int> CreateItem(HttpClient client, string label, int? parentId = null)
    {
        var response = await client.PostAsJsonAsync("/api/item", new
        {
            label, icon = "", parentId, attributes = "{}",
            children = Array.Empty<object>(), attachments = Array.Empty<object>(),
        });
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), await response.Content.ReadAsStringAsync());
        return (await response.Content.ReadFromJsonAsync<JsonElement>(Json)).GetProperty("id").GetInt32();
    }

    protected Task<int> CreateItem(string label, int? parentId = null) => CreateItem(Client, label, parentId);

    protected async Task<int> CountItems()
    {
        using var scope = PersonaScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        return await context.Items.IgnoreQueryFilters().CountAsync();
    }

    protected static string FixturePath(string name) =>
        Path.Combine(TestContext.CurrentContext.TestDirectory, "Fixtures", name);

    protected async Task<HttpResponseMessage> PostFixture(string route, string fixture, string contentType)
    {
        using var payload = new MultipartFormDataContent();
        var file = new ByteArrayContent(await File.ReadAllBytesAsync(FixturePath(fixture)));
        file.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        payload.Add(file, "file", fixture);
        payload.Add(new StringContent(OrganizationConfiguration.DefaultTenantId.ToString()), "organizationId");
        return await Client.PostAsync(route, payload);
    }

    protected async Task<JsonElement> Preview(string fixture, string contentType = Xlsx)
    {
        var response = await PostFixture("/api/import/preview", fixture, contentType);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), await response.Content.ReadAsStringAsync());
        return await response.Content.ReadFromJsonAsync<JsonElement>(Json);
    }

    protected async Task<HttpResponseMessage> PostImport(string fixture, string contentType = Xlsx,
        bool? includeYellow = true, IEnumerable<string>? skipCodes = null)
    {
        using var payload = new MultipartFormDataContent();
        var file = new ByteArrayContent(await File.ReadAllBytesAsync(FixturePath(fixture)));
        file.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        payload.Add(file, "file", fixture);
        payload.Add(new StringContent(OrganizationConfiguration.DefaultTenantId.ToString()), "organizationId");
        if (includeYellow is { } include) payload.Add(new StringContent(include ? "true" : "false"), "includeYellow");
        foreach (var code in skipCodes ?? Array.Empty<string>()) payload.Add(new StringContent(code), "skipCodes");
        return await Client.PostAsync("/api/import", payload);
    }

    protected async Task<JsonElement> Import(string fixture, string contentType = Xlsx,
        bool includeYellow = true, string[]? skipCodes = null)
    {
        var response = await PostImport(fixture, contentType, includeYellow, skipCodes);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), await response.Content.ReadAsStringAsync());
        return await response.Content.ReadFromJsonAsync<JsonElement>(Json);
    }

    protected static IEnumerable<JsonElement> Items(JsonElement preview) =>
        preview.GetProperty("sheets").EnumerateArray().SelectMany(ItemsOfSheet);

    protected static IEnumerable<JsonElement> ItemsOfSheet(JsonElement sheet) =>
        sheet.GetProperty("groups").EnumerateArray()
            .SelectMany(group => group.GetProperty("items").EnumerateArray());

    protected static string? Label(JsonElement item) => item.GetProperty("label").GetString();
}
