using System.Text.Json;
using IMCAPI.DB;
using IMCAPI.DB.Entities;
using Microsoft.EntityFrameworkCore;

namespace IMCAPI.Services;

/// <summary>Why an attribute bag was refused, in the words the API answers with.</summary>
public sealed record AttributeRefusal(string Title, string Detail);

/// <summary>
/// The code/label contract on item writes: every key must be the code of an Attribute constant
/// (or one of the legacy keys), and a list value must resolve to a constant in the value group
/// the key names. A value spelled as a label — or in any case — is normalized to the code and
/// stored as the code, the same resolution the importer applies, so renaming or translating a
/// label never leaves an item unsaveable. An unknown code is a refusal that names it; the item is
/// not written. The refusal is a domain answer — the HTTP layer turns it into its 400.
/// </summary>
public sealed class ItemAttributes
{
    private readonly ApplicationContext _context;

    public ItemAttributes(ApplicationContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Attribute keys that predate the catalog contract and carry free values: the importer writes
    /// them and <see cref="ItemImporter.ReadCode"/> reads the item's code back from
    /// "Code", so they are accepted beside the catalog-driven keys, never inside one.
    /// </summary>
    public static readonly HashSet<string> LegacyAttributeKeys = new(StringComparer.Ordinal)
    {
        "Code", "Reference", "Serial", "Dimensions",
    };

    /// <summary>
    /// Validates the bag an item carries and stores the normalized form back on it.
    /// Answers the refusal, if any; the item is not written when there is one.
    /// </summary>
    public async Task<AttributeRefusal?> NormalizeAsync(Item data)
    {
        var (refusal, normalized) = await ResolveAsync(data.Attributes);
        if (refusal is not null) return refusal;
        data.Attributes = normalized;
        return null;
    }

    /// <summary>
    /// Validates one attribute bag and answers the normalized form to store (labels resolved to
    /// codes, everything else untouched) beside the refusal, if any. Answers (null, original) when
    /// there is nothing to do.
    /// </summary>
    public async Task<(AttributeRefusal? Refusal, string Attributes)> ResolveAsync(string? attributes)
    {
        if (string.IsNullOrWhiteSpace(attributes)) return (null, attributes ?? "");
        Dictionary<string, string> parsed;
        try
        {
            parsed = JsonSerializer.Deserialize<Dictionary<string, string>>(attributes,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
        }
        catch (JsonException)
        {
            return (new AttributeRefusal("Invalid attributes",
                "attributes must be a JSON object of string values."), attributes);
        }

        var catalog = await _context.Constants.ForOrganization(_context.CurrentTenantId).AsNoTracking()
            .Where(row => row.IsActive)
            .Select(row => new { row.Code, row.Label, row.Group, row.ParentId })
            .ToListAsync();
        // Attributes are tenant-owned here: the seed copies the vocabulary into every organization.
        var attributeDefs = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var row in catalog.Where(row => row.Group == "Attribute"))
            // Keys are codes, period: accepting the display label here would couple stored data to
            // the language of the day, which is exactly what the code/label contract removes.
            attributeDefs.TryAdd(row.Code, row.Code);
        var valuesByGroup = catalog
            // The one row whose code names its group is the group's root, the shelf the values sit
            // on — not a value itself, in the importer's catalogue either.
            .Where(row => row.Code != row.Group)
            .GroupBy(row => row.Group!, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.ToList(), StringComparer.Ordinal);

        foreach (var (key, value) in parsed)
        {
            if (!attributeDefs.TryGetValue(key, out var attributeCode))
            {
                if (LegacyAttributeKeys.Contains(key)) continue;
                return (new AttributeRefusal("Unknown attribute",
                    $"Attribute '{key}' does not exist in the Attribute catalog."), attributes);
            }

            if (string.IsNullOrWhiteSpace(value) || !valuesByGroup.TryGetValue(attributeCode, out var group))
                continue; // a free-text, number or date attribute: the catalog does not constrain it

            // Same tolerance as the importer — code or label, without case — and always stored as
            // the code, so renaming or translating a label never leaves an item unsaveable.
            var code = group.Where(row => string.Equals(row.Code, value, StringComparison.OrdinalIgnoreCase))
                .Select(row => row.Code).FirstOrDefault()
                ?? group.Where(row => string.Equals(row.Label, value, StringComparison.OrdinalIgnoreCase))
                    .Select(row => row.Code).FirstOrDefault();
            if (code is null)
                return (new AttributeRefusal("Unknown value",
                    $"Value '{value}' is not a code of attribute '{attributeCode}'."), attributes);
            if (!string.Equals(code, value, StringComparison.Ordinal)) parsed[key] = code;
        }

        return (null, JsonSerializer.Serialize(parsed));
    }
}
