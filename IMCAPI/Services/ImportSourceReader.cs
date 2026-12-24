using System.Text.RegularExpressions;
using ExcelDataReader;

namespace IMCAPI.Services;

internal sealed record RawRow(int Row, string Sheet, Dictionary<string, string> Cells,
    IReadOnlyList<string?> Columns, IReadOnlyDictionary<string, string?>? Raw = null,
    IReadOnlyDictionary<string, string>? Attributes = null);

internal static class ImportSourceReader
{
    public static List<(string Name, List<RawRow> Rows)> ReadSource(Stream stream, ImportFormat format,
        string? sourceName) => format == ImportFormat.Csv ? ReadCsv(stream, sourceName) : ReadWorkbook(stream);

    private static List<(string Name, List<RawRow> Rows)> ReadWorkbook(Stream stream)
    {
        using var reader = ExcelReaderFactory.CreateReader(stream);
        return ReadSheets(reader);
    }

    private static List<(string Name, List<RawRow> Rows)> ReadCsv(Stream stream, string? sourceName)
    {
        var name = Normalize(sourceName);
        if (name.Length == 0) name = "HOJA 1";

        var rows = new List<RawRow>();
        var rowNumber = 0;
        foreach (var record in CsvSheetReader.Read(stream))
        {
            rowNumber++;
            if (RawRowAt(rowNumber, name, record) is { } row) rows.Add(row);
        }

        return rows.Count == 0 ? new() : new() { (name, rows) };
    }

    private static RawRow? RawRowAt(int rowNumber, string sheet, IEnumerable<string?> values)
    {
        var cells = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var original = values.ToArray();
        var column = 0;
        foreach (var value in original)
        {
            var text = value?.Trim() ?? string.Empty;
            if (text.Length > 0) cells[$"col{column}"] = text;
            column++;
        }

        return cells.Count == 0 ? null : new RawRow(rowNumber, sheet, cells, original);
    }

    private static List<(string Name, List<RawRow> Rows)> ReadSheets(IExcelDataReader reader)
    {
        var sheets = new List<(string, List<RawRow>)>();
        do
        {
            var name = string.IsNullOrWhiteSpace(reader.Name) ? $"Hoja {sheets.Count + 1}" : reader.Name.Trim();
            var rows = new List<RawRow>();
            var rowNumber = 0;
            while (reader.Read())
            {
                rowNumber++;
                var values = new string?[reader.FieldCount];
                for (var column = 0; column < reader.FieldCount; column++)
                    values[column] = Convert.ToString(reader.GetValue(column));
                if (RawRowAt(rowNumber, name, values) is { } row) rows.Add(row);
            }

            if (rows.Count > 0) sheets.Add((name, rows));
        } while (reader.NextResult());

        return sheets;
    }

    private static readonly Dictionary<string, string[]> HeaderAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["code"] = new[] { "CONSECUTIVO", "CODIGO", "CÓDIGO", "CODE", "ID", "PLACA" },
        ["subcategory"] = new[] { "SUB CATEGORIA", "SUB CATEGORÍA", "SUBCATEGORIA", "CATEGORIA", "GRUPO" },
        ["brand"] = new[] { "MARCA", "BRAND" },
        ["reference"] = new[] { "REFERENCIA", "REFERENCE", "MODELO" },
        ["description"] = new[] { "DESCRIPCION", "DESCRIPCIÓN", "DESCRIPTION", "NOMBRE", "ELEMENTO" },
        ["serial"] = new[] { "SERIAL", "SERIE", "S/N" },
        ["notes"] = new[] { "NOTAS", "NOTES", "OBSERVACIONES" },
    };

    public static Dictionary<string, string> HeaderMap(IReadOnlyDictionary<string, string> headerCells)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (column, text) in headerCells)
        {
            var normalized = Normalize(text);
            foreach (var (field, aliases) in HeaderAliases)
            {
                if (map.ContainsKey(field)) continue;
                if (aliases.Any(alias => Normalize(alias) == normalized))
                {
                    map[field] = column;
                    break;
                }
            }

            if (normalized.StartsWith("DIMENSION", StringComparison.Ordinal) && !map.ContainsKey("dimensions"))
                map["dimensions"] = column;
        }

        return map;
    }

    public static RawRow MapCells(RawRow row, IReadOnlyDictionary<string, string> header,
        IReadOnlyList<string> sourceHeader)
    {
        var cells = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (field, column) in header)
        {
            if (row.Cells.TryGetValue(column, out var value)) cells[field] = value;
        }

        var raw = new Dictionary<string, string?>(StringComparer.Ordinal);
        for (var column = 0; column < sourceHeader.Count; column++)
            if (sourceHeader[column].Length > 0 && !raw.ContainsKey(sourceHeader[column]))
                raw[sourceHeader[column]] = column < row.Columns.Count ? row.Columns[column] : null;
        return row with { Cells = cells, Raw = raw };
    }

    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        var trimmed = value.Trim().Trim('\uFEFF');
        return Regex.Replace(trimmed, @"\s+", " ").ToUpperInvariant();
    }

    public static string Clean(string? value) => Normalize(value);

    public static string? CleanOrNull(string? value)
    {
        var normalized = Normalize(value);
        return normalized.Length == 0 ? null : normalized;
    }
}
