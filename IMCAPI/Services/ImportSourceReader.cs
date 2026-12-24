using System.Text.RegularExpressions;
using ExcelDataReader;

namespace IMCAPI.Services;

/// <summary>
/// One row of the source file as it was read: text cells keyed the way the header map reads them
/// (col0, col1, ...), numbered as the user sees it, and still carrying its original columns so a
/// preview can show the file's own spelling.
/// </summary>
internal sealed record RawRow(int Row, string Sheet, Dictionary<string, string> Cells,
    IReadOnlyList<string?> Columns, IReadOnlyDictionary<string, string?>? Raw = null,
    IReadOnlyDictionary<string, string>? Attributes = null);

/// <summary>
/// Opens an import source with the reader its format asks for and answers one shape — a sheet name
/// and its rows of text cells — so everything downstream (the judging, the preview, the write) is
/// shared. It knows nothing about the database and judges nothing: reading only.
/// </summary>
internal static class ImportSourceReader
{
    public static List<(string Name, List<RawRow> Rows)> ReadSource(Stream stream, ImportFormat format,
        string? sourceName) => format == ImportFormat.Csv ? ReadCsv(stream, sourceName) : ReadWorkbook(stream);

    private static List<(string Name, List<RawRow> Rows)> ReadWorkbook(Stream stream)
    {
        using var reader = ExcelReaderFactory.CreateReader(stream);
        return ReadSheets(reader);
    }

    /// <summary>
    /// A CSV has no sheets, so the file is the sheet: its name — the controller passes the file name
    /// without extension — becomes the root of the tree, and every row is read as text and mapped
    /// through the same header aliases the workbook path uses.
    /// </summary>
    private static List<(string Name, List<RawRow> Rows)> ReadCsv(Stream stream, string? sourceName)
    {
        var name = Normalize(sourceName);
        if (name.Length == 0) name = "HOJA 1";

        var rows = new List<RawRow>();
        var rowNumber = 0;
        foreach (var record in CsvSheetReader.Read(stream))
        {
            rowNumber++;
            // The number is the record's, not the line's: a quoted field may run over several lines,
            // and an issue should point at the row the user counts in the spreadsheet.
            if (RawRowAt(rowNumber, name, record) is { } row) rows.Add(row);
        }

        return rows.Count == 0 ? new() : new() { (name, rows) };
    }

    /// <summary>
    /// One row of text cells, keyed the way the header map reads them and numbered as the user sees it.
    /// Empty cells are absent: a row of nothing is not a record.
    /// </summary>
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

    /// <summary>
    /// Streams every sheet once, keeping the spreadsheet row number so an issue points at the row
    /// the user sees in Excel. No typed data set: the file is read as strings and nothing is guessed.
    /// </summary>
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

    /// <summary>Column names the sheet may use, mapped to the one name the importer speaks.</summary>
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

    /// <summary>Trim, collapse inner runs of spaces and drop the BOM some exports carry.</summary>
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
