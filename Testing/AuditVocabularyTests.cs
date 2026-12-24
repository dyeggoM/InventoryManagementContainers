using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using IMCAPI.Services;
using Microsoft.EntityFrameworkCore;

namespace Testing;

[NonParallelizable]
[TestFixture]
public sealed class AuditVocabularyTests : ApiTestBase
{
    private static IEnumerable<TestCaseData> DeclaredActions() =>
        AuditActions.All.Select(action => new TestCaseData(action)
            .SetName($"AuditFilter_Accepts_{action}"));

    private static readonly Regex WriteCall = new(
        @"(?<![\w])_?audit\w*\s*\??\.\s*WriteAsync\(\s*""(?<action>[^""]+)""", RegexOptions.IgnoreCase);

    private static readonly Regex ActionAssignment = new(@"\bAction\s*=\s*""(?<action>[^""]+)""");

    [TestCaseSource(nameof(DeclaredActions))]
    public async Task AuditFilterAcceptsEveryDeclaredAction(string action)
    {
        var response = await Client.GetAsync($"/api/audit?action={Uri.EscapeDataString(action)}");
        var body = await response.Content.ReadAsStringAsync();
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), $"GET /api/audit?action={action}: {body}");

        var payload = JsonDocument.Parse(body).RootElement;
        Assert.Multiple(() =>
        {
            Assert.That(payload.TryGetProperty("totalCount", out var total), Is.True, "page 1 must answer a total");
            Assert.That(total.ValueKind, Is.EqualTo(JsonValueKind.Number));
            Assert.That(total.GetInt32(), Is.GreaterThanOrEqualTo(0));
            Assert.That(payload.GetProperty("items").ValueKind, Is.EqualTo(JsonValueKind.Array));
        });
    }

    [Test]
    public async Task AuditFilterIsCaseInsensitive()
    {
        var response = await Client.GetAsync("/api/audit?action=itemimport");
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), await response.Content.ReadAsStringAsync());
        var payload = await response.Content.ReadFromJsonAsync<JsonElement>(Json);
        Assert.That(payload.TryGetProperty("totalCount", out _), Is.True);
    }

    [Test]
    public async Task AuditFilterRefusesAnActionOutsideTheVocabulary()
    {
        var response = await Client.GetAsync("/api/audit?action=NotAnAuditAction");
        var body = await response.Content.ReadAsStringAsync();
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), body);
            Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
            Assert.That(body, Does.Contain("action is not a recognized audit action"));
        });
    }

    [Test]
    public void TheVocabularyHoldsEveryDeclaredConstant()
    {
        var declared = typeof(AuditActions)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field is { IsLiteral: true, IsInitOnly: false } && field.FieldType == typeof(string))
            .Select(field => (string)field.GetRawConstantValue()!)
            .ToList();

        Assert.Multiple(() =>
        {
            Assert.That(declared, Is.Not.Empty);
            Assert.That(AuditActions.All, Is.Unique, "the vocabulary repeats a name");
            Assert.That(AuditActions.All, Is.EquivalentTo(declared),
                "every public const string in AuditActions belongs in All, and All holds nothing else");
        });
    }

    [Test]
    public void TheInterceptorNamesEveryWriteWithTheVocabulary()
    {
        var reachable = new[] { EntityState.Added, EntityState.Modified, EntityState.Deleted };
        var flags = new[] { false, true };
        var produced = new List<string>();
        foreach (var state in reachable)
        foreach (var isRole in flags)
        foreach (var isSoftDelete in flags)
        foreach (var isRestore in flags)
            produced.Add(AuditActions.ForChange(state, isRoleChange: isRole, isSoftDelete: isSoftDelete,
                isRestore: isRestore));

        Assert.Multiple(() =>
        {
            Assert.That(produced.Except(AuditActions.All),
                Is.Empty, "the interceptor would name a row something the reader refuses");
            Assert.That(produced, Does.Contain(AuditActions.Create).And.Contain(AuditActions.Update)
                .And.Contain(AuditActions.Delete).And.Contain(AuditActions.SoftDelete)
                .And.Contain(AuditActions.Restore).And.Contain(AuditActions.RoleChange));
        });

        foreach (var state in new[] { EntityState.Detached, EntityState.Unchanged })
            Assert.Throws<InvalidOperationException>(() => AuditActions.ForChange(state, false, false, false),
                $"an entity state the interceptor never writes must refuse, not name ({state})");
    }

    [Test]
    public void EveryActionLiteralInTheApiIsInTheVocabulary()
    {
        var root = ApiSourceRoot();
        var written = new SortedDictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (var file in Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories))
        {
            if (file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
                || file.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
                continue;
            var lines = File.ReadAllLines(file);
            for (var index = 0; index < lines.Length; index++)
            {
                foreach (var regex in new[] { WriteCall, ActionAssignment })
                foreach (Match match in regex.Matches(lines[index]))
                {
                    var action = match.Groups["action"].Value;
                    if (!written.TryGetValue(action, out var sites)) written[action] = sites = [];
                    sites.Add($"{Path.GetFileName(file)}:{index + 1}");
                }
            }
        }

        var unknown = written.Keys.Where(action => AuditActions.Canonical(action) != action).ToList();
        Assert.Multiple(() =>
        {
            Assert.That(written, Is.Not.Empty, $"no writer literals found under {root}");
            Assert.That(unknown, Is.Empty,
                "these audit actions are written but not declared in AuditActions: "
                + string.Join("; ", unknown.Select(action => $"{action} at {string.Join(", ", written[action])}")));
        });
    }

    private static string ApiSourceRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var candidate = Path.Combine(directory.FullName, "IMCAPI");
            if (File.Exists(Path.Combine(candidate, "IMCAPI.csproj"))) return candidate;
        }
        Assert.Fail($"could not find IMCAPI/IMCAPI.csproj above {AppContext.BaseDirectory}");
        return "";
    }
}
