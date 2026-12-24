using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Testing;

public sealed class ApiFactory : WebApplicationFactory<IMCAPI.Program>
{
    private readonly string _root =
        Path.Combine(Path.GetTempPath(), "imc-api-tests", Guid.NewGuid().ToString("N"));

    private readonly int? _authPermitLimit;
    private readonly int? _maxDepth;

    public ApiFactory(int? authPermitLimit = null, int? maxDepth = null)
    {
        _authPermitLimit = authPermitLimit;
        _maxDepth = maxDepth;
        Directory.CreateDirectory(MediaRoot);
    }

    public string DatabasePath => Path.Combine(_root, "test.db");

    public string MediaRoot => Path.Combine(_root, "media-store");

    public new HttpClient CreateClient() => base.CreateClient();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        Directory.CreateDirectory(MediaRoot);

        builder.UseEnvironment("Development");

        foreach (var (key, value) in Settings())
            builder.UseSetting(key, value);
        if (_maxDepth is int depth) builder.UseSetting("Items:MaxDepth", depth.ToString());
    }

    private Dictionary<string, string> Settings() => new()
    {
        ["ConnectionStrings:DefaultConnection"] = $"Data Source={DatabasePath}",
        ["Media:Root"] = MediaRoot,
        ["CORS:AllowedCors"] = "http://localhost",
        ["Auth:Jwt:Key"] = "test-signing-key-with-at-least-32-bytes-123456",
        ["Auth:Jwt:Issuer"] = "InventoryManagementContainers.Tests",
        ["Auth:Enforce"] = "true",
        ["Auth:Bootstrap:Email"] = "bootstrap@example.test",
        ["Auth:Bootstrap:Password"] = "AuthTest!Secure123",
        ["Auth:RateLimit:PermitLimit"] = (_authPermitLimit ?? 100000).ToString(),
        ["Auth:RateLimit:WindowSeconds"] = "60",
    };

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        try
        {
            Directory.Delete(_root, recursive: true);
        }
        catch (IOException)
        {
        }
    }
}
