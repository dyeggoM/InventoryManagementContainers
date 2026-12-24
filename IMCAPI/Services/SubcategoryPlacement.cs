using System.Text.RegularExpressions;
using IMCAPI.DB;
using Microsoft.EntityFrameworkCore;

namespace IMCAPI.Services;

public sealed class SubcategoryPlacement
{
    private static readonly Dictionary<string, string> SubcategoryAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["GTAR COMBO"] = "GTR COMBO",
        ["GTR-COMBO"] = "GTR COMBO",
        ["TECALDO SENCILLA"] = "BASE TECLADO SENCILLA",
        ["BASE DE BRAZO"] = "BASE TIPO BOOM",
        ["MICROFONOS"] = "MICROFONO",
    };

    private readonly ApplicationContext _context;

    public SubcategoryPlacement(ApplicationContext context) => _context = context;

    internal sealed record Placement(string Category, string Group, string? Note, bool Certain,
        Suggestion? Suggestion = null);

    internal sealed record Suggestion(string Label, string Category, int Percent);

    internal sealed record CategoryValue(string Category, string Label, string Normalized);

    internal sealed record CategoryMap(IReadOnlyDictionary<string, CategoryValue> Subs,
        IReadOnlyDictionary<string, string> CategoryByLabel, string Fallback);

    private static string Clean(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        var trimmed = value.Trim().Trim('\uFEFF');
        return Regex.Replace(trimmed, @"\s+", " ").ToUpperInvariant();
    }

    private static readonly Dictionary<char, char> Diacritics = new()
    {
        ['Á'] = 'A', ['À'] = 'A', ['Ä'] = 'A', ['Â'] = 'A',
        ['É'] = 'E', ['È'] = 'E', ['Ë'] = 'E', ['Ê'] = 'E',
        ['Í'] = 'I', ['Ì'] = 'I', ['Ï'] = 'I', ['Î'] = 'I',
        ['Ó'] = 'O', ['Ò'] = 'O', ['Ö'] = 'O', ['Ô'] = 'O',
        ['Ú'] = 'U', ['Ù'] = 'U', ['Ü'] = 'U', ['Û'] = 'U',
        ['Ñ'] = 'N', ['Ç'] = 'C', ['Ý'] = 'Y',
    };

    private static string MatchKey(string? value)
    {
        var folded = Clean(value);
        var plain = new System.Text.StringBuilder(folded.Length);
        foreach (var ch in folded) plain.Append(Diacritics.TryGetValue(ch, out var bare) ? bare : ch);

        return Regex.Replace(plain.ToString()
                .Replace('-', ' ').Replace('_', ' ').Replace('.', ' ').Replace('/', ' '),
            @"\s+", " ").Trim();
    }

    internal async Task<CategoryMap> LoadAsync(int organizationId, CancellationToken cancellationToken)
    {
        var rows = await _context.Constants.ForOrganization(organizationId).AsNoTracking()
            .Where(row => row.IsActive && row.Group != null)
            .Select(row => new { row.Id, row.Group, row.Label, row.Code, row.ParentId })
            .ToListAsync(cancellationToken);

        var categories = rows
            .Where(row => string.Equals(row.Group, "Category", StringComparison.OrdinalIgnoreCase))
            .Where(row => !string.IsNullOrWhiteSpace(row.Label))
            .ToList();
        var categoryById = categories.ToDictionary(row => row.Id);

        var byLabel = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var row in categories)
        {
            byLabel.TryAdd(MatchKey(row.Label), row.Label);
            if (!string.IsNullOrWhiteSpace(row.Code)) byLabel.TryAdd(MatchKey(row.Code), row.Label);
        }

        var subs = new Dictionary<string, CategoryValue>(StringComparer.Ordinal);
        foreach (var row in rows.Where(row => !string.Equals(row.Group, "Category", StringComparison.OrdinalIgnoreCase)))
        {
            var category = row.ParentId is int parentId && categoryById.TryGetValue(parentId, out var parent)
                ? parent.Label
                : byLabel.TryGetValue(MatchKey(row.Group), out var named) ? named : null;
            if (category is null) continue;

            var value = new CategoryValue(category, Clean(row.Label), MatchKey(row.Label));
            if (value.Normalized.Length > 0) subs.TryAdd(value.Normalized, value);
            if (!string.IsNullOrWhiteSpace(row.Code))
            {
                var codeKey = MatchKey(row.Code);
                if (codeKey.Length > 0) subs.TryAdd(codeKey, value);
            }
        }

        var fallback = categories.Where(row => row.Code == "Other").Select(row => row.Label).FirstOrDefault()
            ?? categories.Select(row => row.Label).FirstOrDefault(label => MatchKey(label) == "OTHER")
            ?? categories.Select(row => row.Label).FirstOrDefault()
            ?? "Other";

        return new CategoryMap(subs, byLabel, fallback);
    }

    internal static Placement Resolve(string? subcategory, string sheet, CategoryMap map,
        SortedSet<string> normalizations)
    {
        var input = MatchKey(subcategory);
        if (input.Length == 0)
        {
            return new Placement(map.Fallback, Clean(sheet), $"La fila no trae subcategoría: se agrupa por su hoja «{Clean(sheet)}».", false);
        }

        if (map.Subs.TryGetValue(input, out var exact))
            return new Placement(exact.Category, exact.Label, null, true);

        if (SubcategoryAliases.TryGetValue(input, out var alias) && map.Subs.TryGetValue(MatchKey(alias), out var aliased))
        {
            normalizations.Add($"«{Clean(subcategory)}» → «{aliased.Label}»");
            return new Placement(aliased.Category, aliased.Label, $"Subcategoría corregida «{Clean(subcategory)}» → «{aliased.Label}».", true);
        }

        if (map.CategoryByLabel.TryGetValue(input, out var asCategory))
            return new Placement(asCategory, asCategory, $"«{Clean(subcategory)}» es una categoría: el elemento cuelga directamente de ella.", false);

        var completes = new List<CategoryValue>();
        var plurals = new List<CategoryValue>();
        var truncates = new List<CategoryValue>();
        foreach (var candidate in map.Subs.Values)
        {
            if (candidate.Normalized == input) continue;
            if (candidate.Normalized.EndsWith(" " + input, StringComparison.Ordinal)
                || candidate.Normalized.StartsWith(input + " ", StringComparison.Ordinal)) completes.Add(candidate);
            else if (candidate.Normalized == input + "S" || input == candidate.Normalized + "S") plurals.Add(candidate);
            else if (input.EndsWith(" " + candidate.Normalized, StringComparison.Ordinal)
                || input.StartsWith(candidate.Normalized + " ", StringComparison.Ordinal)) truncates.Add(candidate);
        }

        var pool = completes.Count > 0 ? completes : plurals.Count > 0 ? plurals : truncates;
        if (pool.Count > 0 && pool.Select(candidate => candidate.Category).Distinct(StringComparer.Ordinal).Count() == 1)
        {
            var category = pool[0].Category;
            var words = pool.Min(candidate => candidate.Normalized.Split(' ').Length);
            var best = pool.Where(candidate => candidate.Normalized.Split(' ').Length == words).ToList();
            if (best.Count == 1)
            {
                normalizations.Add($"«{Clean(subcategory)}» → «{best[0].Label}»");
                return new Placement(category, best[0].Label, $"«{Clean(subcategory)}» se coloca en «{best[0].Label}».", false);
            }

            return new Placement(category, Clean(subcategory),
                $"«{Clean(subcategory)}» encaja con varias subcategorías de «{category}»: se agrupa con su propio nombre.", false);
        }

        var suggestion = pool.Count == 0 ? SimilaritySuggestion(input, map) : null;
        if (suggestion is not null)
            return new Placement(suggestion.Category, suggestion.Label,
                $"«{Clean(subcategory)}» no está en la configuración; se propone «{suggestion.Label}» ({suggestion.Category}) por similitud ({suggestion.Percent}%).",
                false, suggestion);

        return new Placement(map.Fallback, Clean(subcategory),
            $"«{Clean(subcategory)}» no está en la configuración: se coloca en «{map.Fallback}» para revisarla.", false);
    }

    private static Suggestion? SimilaritySuggestion(string input, CategoryMap map)
    {
        CategoryValue? winner = null;
        var best = 0d;
        var second = 0d;
        foreach (var candidate in map.Subs.Values)
        {
            if (!WordGuard(input, candidate.Normalized)) continue;
            var score = JaroWinkler(input, candidate.Normalized);
            if (score > best)
            {
                second = best;
                best = score;
                winner = candidate;
            }
            else if (score > second) second = score;
        }

        return winner is not null && best >= 0.80 && best - second >= 0.02
            ? new Suggestion(winner.Label, winner.Category, (int)Math.Round(best * 100, MidpointRounding.AwayFromZero))
            : null;
    }

    private static bool WordGuard(string input, string candidate)
    {
        var inputWords = input.Split(' ');
        var candidateWords = candidate.Split(' ');
        if (inputWords.Length == 1 && candidateWords.Length == 1)
            return SharedPrefix(input, candidate, 4);
        if (ContainsWholeWords(input, candidate) || ContainsWholeWords(candidate, input)) return true;
        return inputWords.Length > 1 && candidateWords.Length > 1
            && inputWords[0] == candidateWords[0]
            && SharedPrefix(inputWords[1], candidateWords[1], 4);
    }

    private static bool SharedPrefix(string left, string right, int length) =>
        left.Length >= length && right.Length >= length
        && string.CompareOrdinal(left, 0, right, 0, length) == 0;

    private static bool ContainsWholeWords(string longer, string shorter) =>
        longer.StartsWith(shorter + " ", StringComparison.Ordinal)
        || longer.EndsWith(" " + shorter, StringComparison.Ordinal);

    private static double JaroWinkler(string left, string right)
    {
        if (left == right) return 1;
        var distance = Math.Max(0, Math.Max(left.Length, right.Length) / 2 - 1);
        var leftMatches = new bool[left.Length];
        var rightMatches = new bool[right.Length];
        var matches = 0;
        for (var i = 0; i < left.Length; i++)
        {
            for (var j = Math.Max(0, i - distance); j < Math.Min(right.Length, i + distance + 1); j++)
            {
                if (rightMatches[j] || left[i] != right[j]) continue;
                leftMatches[i] = rightMatches[j] = true;
                matches++;
                break;
            }
        }
        if (matches == 0) return 0;

        var transpositions = 0;
        var rightIndex = 0;
        for (var i = 0; i < left.Length; i++)
        {
            if (!leftMatches[i]) continue;
            while (!rightMatches[rightIndex]) rightIndex++;
            if (left[i] != right[rightIndex]) transpositions++;
            rightIndex++;
        }
        var jaro = (matches / (double)left.Length + matches / (double)right.Length
            + (matches - transpositions / 2d) / matches) / 3;
        var prefix = 0;
        while (prefix < Math.Min(4, Math.Min(left.Length, right.Length)) && left[prefix] == right[prefix]) prefix++;
        return jaro + prefix * 0.1 * (1 - jaro);
    }
}
