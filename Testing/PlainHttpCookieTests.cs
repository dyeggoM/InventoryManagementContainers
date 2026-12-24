using System.Net;
using System.Net.Http.Json;
using IMCAPI.Startup;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Testing;

[TestFixture]
public sealed class PlainHttpCookieTests
{
    private static WebApplicationFactory<IMCAPI.Program> Host(bool allowPlainHttp) =>
        Host(allowPlainHttp ? "true" : null);

    private static WebApplicationFactory<IMCAPI.Program> Host(string? allowPlainHttp)
    {
        var root = Path.Combine(Path.GetTempPath(), "imc-plain-http-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);

        return new WebApplicationFactory<IMCAPI.Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");
            builder.UseSetting("ConnectionStrings:DefaultConnection",
                $"Data Source={Path.Combine(root, "plain-http.db")}");
            builder.UseSetting("Media:Root", Path.Combine(root, "media"));
            builder.UseSetting("CORS:AllowedCors", "http://localhost");
            builder.UseSetting("Auth:Jwt:Key", "test-signing-key-with-at-least-32-bytes-123456");
            builder.UseSetting("Auth:Jwt:Issuer", "InventoryManagementContainers.Tests");
            builder.UseSetting("Auth:Enforce", "true");
            builder.UseSetting("Auth:Bootstrap:Email", "bootstrap@example.test");
            builder.UseSetting("Auth:Bootstrap:Password", "AuthTest!Secure123");
            builder.UseSetting("Auth:RateLimit:PermitLimit", "100000");
            builder.UseSetting("Auth:RateLimit:WindowSeconds", "60");
            if (allowPlainHttp is not null) builder.UseSetting("Auth:AllowPlainHttp", allowPlainHttp);
        });
    }

    private static string RefreshCookie(HttpResponseMessage response) => RefreshCookieHeader(response).Split(';')[0];

    private static string RefreshCookieHeader(HttpResponseMessage response) => response.Headers.GetValues("Set-Cookie")
        .Single(value => value.StartsWith("imc_refresh=", StringComparison.Ordinal));

    [Test]
    public async Task InProduction_WithoutTheFlag_TheRefreshCookieStaysSecure()
    {
        using var factory = Host(allowPlainHttp: false);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });

        var login = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "bootstrap@example.test", password = "AuthTest!Secure123" });

        Assert.That(login.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var cookie = login.Headers.GetValues("Set-Cookie")
            .Single(value => value.StartsWith("imc_refresh=", StringComparison.Ordinal));
        Assert.That(cookie, Does.Contain("secure").IgnoreCase,
            "a plain HTTP request in Production keeps the Secure cookie while the flag is absent");
    }

    [Test]
    public async Task InProduction_WithTheFlag_TheRefreshCookieTravelsOverHttpAndRefreshStillRotates()
    {
        using var factory = Host(allowPlainHttp: true);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });

        var login = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "bootstrap@example.test", password = "AuthTest!Secure123" });
        Assert.That(login.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var loginCookie = RefreshCookie(login);
        Assert.That(loginCookie, Does.Not.Contain("secure").IgnoreCase,
            "the flag lets the refresh cookie travel over plain HTTP in Production");

        using var refresh = new HttpRequestMessage(HttpMethod.Post, "/api/auth/refresh");
        refresh.Headers.TryAddWithoutValidation("Cookie", loginCookie);
        var refreshed = await client.SendAsync(refresh);
        Assert.That(refreshed.StatusCode, Is.EqualTo(HttpStatusCode.OK), await refreshed.Content.ReadAsStringAsync());

        var refreshedCookie = RefreshCookie(refreshed);
        Assert.That(refreshedCookie, Does.Not.Contain("secure").IgnoreCase);
        Assert.That(refreshedCookie, Is.Not.EqualTo(loginCookie));
        var payload = await refreshed.Content.ReadFromJsonAsync<Dictionary<string, object>>();
        Assert.That(payload, Does.ContainKey("access_token"));
    }

    [Test]
    public async Task InProduction_WithTheFlag_TheRefreshIsStillRefusedWithoutACookie()
    {
        using var factory = Host(allowPlainHttp: true);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });

        var login = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "bootstrap@example.test", password = "AuthTest!Secure123" });
        Assert.That(login.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        Assert.That((await client.PostAsync("/api/auth/refresh", content: null)).StatusCode,
            Is.EqualTo(HttpStatusCode.Unauthorized),
            "without a cookie the refresh is still refused: the flag is not an authentication bypass");
    }

    [TestCase("1")]
    [TestCase("yes")]
    [TestCase("ON")]
    [TestCase("  On  ")]
    public async Task InProduction_WithATrueSpelling_TheRefreshCookieTravelsOverHttp(string value)
    {
        using var factory = Host(value);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });

        var login = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "bootstrap@example.test", password = "AuthTest!Secure123" });

        Assert.That(login.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(RefreshCookieHeader(login), Does.Not.Contain("secure").IgnoreCase,
            $"'{value}' is a true spelling of the flag, so the cookie travels over plain HTTP");
    }

    [TestCase("0")]
    [TestCase("off")]
    [TestCase(" FALSE ")]
    public async Task InProduction_WithAFalseSpelling_TheRefreshCookieStaysSecure(string value)
    {
        using var factory = Host(value);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });

        var login = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "bootstrap@example.test", password = "AuthTest!Secure123" });

        Assert.That(login.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(RefreshCookieHeader(login), Does.Contain("secure").IgnoreCase,
            $"'{value}' is a false spelling of the flag, so the cookie keeps Secure");
    }

    [TestCase("")]
    [TestCase("   ")]
    public async Task InProduction_WithABlankValue_TheCookieStaysSecureAsIfTheFlagWereAbsent(string value)
    {
        using var factory = Host(value);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });

        var login = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "bootstrap@example.test", password = "AuthTest!Secure123" });

        Assert.That(login.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(RefreshCookieHeader(login), Does.Contain("secure").IgnoreCase,
            "a blank value counts as unset, so the refresh cookie keeps Secure");
    }

    [Test]
    public async Task InProduction_WithAnUnrecognizedValue_TheCookieStaysSecure()
    {
        using var factory = Host("maybe");
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });

        var login = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "bootstrap@example.test", password = "AuthTest!Secure123" });

        Assert.That(login.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(RefreshCookieHeader(login), Does.Contain("secure").IgnoreCase,
            "an unrecognized value is treated as false, so the cookie keeps Secure");
    }

    [Test]
    public void ReadPlainHttp_WithAnUnrecognizedValue_IsFalseAndFlaggedForTheBootWarning()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Auth:AllowPlainHttp"] = "maybe"
        }).Build();

        var read = AuthSetup.ReadPlainHttp(configuration);

        Assert.Multiple(() =>
        {
            Assert.That(read.Allowed, Is.False, "an unrecognized value is treated as false");
            Assert.That(read.Unrecognized, Is.True, "the boot warnings must be able to flag it");
            Assert.That(read.Raw, Is.EqualTo("maybe"));
            Assert.That(read.Source, Is.EqualTo("Auth:AllowPlainHttp"));
        });
    }

    [Test]
    public void ReadPlainHttp_WithWhitespaceEnv_FallsBackToTheConfigurationValue()
    {
        var previous = Environment.GetEnvironmentVariable("AUTH_ALLOW_PLAIN_HTTP");
        try
        {
            Environment.SetEnvironmentVariable("AUTH_ALLOW_PLAIN_HTTP", "   ");
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Auth:AllowPlainHttp"] = "true"
            }).Build();

            var read = AuthSetup.ReadPlainHttp(configuration);

            Assert.Multiple(() =>
            {
                Assert.That(read.Allowed, Is.True, "a whitespace env var counts as unset, so the configuration value wins");
                Assert.That(read.Unrecognized, Is.False);
            });
        }
        finally
        {
            Environment.SetEnvironmentVariable("AUTH_ALLOW_PLAIN_HTTP", previous);
        }
    }

    [Test]
    public void ReadPlainHttp_WithUnrecognizedEnv_IsFlaggedWithTheEnvSource()
    {
        var previous = Environment.GetEnvironmentVariable("AUTH_ALLOW_PLAIN_HTTP");
        try
        {
            Environment.SetEnvironmentVariable("AUTH_ALLOW_PLAIN_HTTP", "maybe");
            var configuration = new ConfigurationBuilder().Build();

            var read = AuthSetup.ReadPlainHttp(configuration);

            Assert.Multiple(() =>
            {
                Assert.That(read.Allowed, Is.False);
                Assert.That(read.Unrecognized, Is.True);
                Assert.That(read.Source, Is.EqualTo("AUTH_ALLOW_PLAIN_HTTP"));
            });
        }
        finally
        {
            Environment.SetEnvironmentVariable("AUTH_ALLOW_PLAIN_HTTP", previous);
        }
    }
}
