using NUnit.Framework;

namespace Testing;

/// <summary>
/// The global query filters (soft delete IsActive and the organization boundary) may only be turned
/// off through the named helpers in IMCAPI/DB/TenantQueries.cs — ForOrganization,
/// ForOrganizationIncludingShared and AcrossOrganizations say which organization a query actually
/// reaches. A bare IgnoreQueryFilters() anywhere else in IMCAPI is a boundary this test refuses.
/// </summary>
[TestFixture]
public sealed class TenantQueryGuardTests
{
    private static readonly string[] AllowedFiles = ["DB/TenantQueries.cs"];

    [Test]
    public void IgnoreQueryFilters_IsConfinedToTheNamedHelpers()
    {
        var apiRoot = FindApiRoot();
        Assert.That(apiRoot, Is.Not.Null, "IMCAPI source tree not found above the test directory.");

        var offenders = new List<string>();
        foreach (var file in Directory.GetFiles(apiRoot!, "*.cs", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(apiRoot!, file).Replace('\\', '/');
            if (relative.Contains("/bin/") || relative.Contains("/obj/")) continue;
            if (AllowedFiles.Contains(relative)) continue;
            var line = File.ReadLines(file)
                .Select((text, index) => text.Contains("IgnoreQueryFilters()") ? index + 1 : 0)
                .FirstOrDefault(number => number > 0);
            if (line > 0) offenders.Add($"{relative}:{line}");
        }

        Assert.That(offenders, Is.Empty,
            "IgnoreQueryFilters() must be called through IMCAPI/DB/TenantQueries.cs (ForOrganization, " +
            "ForOrganizationIncludingShared, AcrossOrganizations) so the query names its organization. Found in: " +
            string.Join(", ", offenders));
    }

    private static string? FindApiRoot()
    {
        var dir = TestContext.CurrentContext.TestDirectory;
        for (var current = dir; current is not null; current = Path.GetDirectoryName(current))
        {
            var candidate = Path.Combine(current, "IMCAPI", "DB", "TenantQueries.cs");
            if (File.Exists(candidate)) return Path.Combine(current, "IMCAPI");
        }

        return null;
    }
}
