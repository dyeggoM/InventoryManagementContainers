using System.Text.Json;
using IMCAPI.DB;
using IMCAPI.DB.Entities;
using Microsoft.EntityFrameworkCore;

namespace IMCAPI.Services;

public sealed record AttributeRefusal(string Title, string Detail);

public sealed class ItemAttributes
{
    private readonly ApplicationContext _context;

    public ItemAttributes(ApplicationContext context)
    {
        _context = context;
    }

    public static readonly HashSet<string> LegacyAttributeKeys = new(StringComparer.Ordinal)
    {
        "Code", "Reference", "Serial", "Dimensions",
    };

    public async Task<AttributeRefusal?> NormalizeAsync(Item data)
    {
        var (refusal, normalized) = await ResolveAsync(data.Attributes);
        if (refusal is not null) return refusal;
        data.Attributes = normalized;
        return null;
    }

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
        var attributeDefs = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var row in catalog.Where(row => row.Group == "Attribute"))
            attributeDefs.TryAdd(row.Code, row.Code);
        var valuesByGroup = catalog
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
                continue;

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
