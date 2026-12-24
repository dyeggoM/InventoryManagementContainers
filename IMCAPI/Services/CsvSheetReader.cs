using System.Text;

namespace IMCAPI.Services;

internal static class CsvSheetReader
{
    private static readonly char[] Delimiters = { ',', ';', '\t' };

    private const int DetectionRecords = 64;

    public static List<IReadOnlyList<string>> Read(Stream stream)
    {
        var text = Decode(stream);
        return Parse(text, DetectDelimiter(text));
    }

    private static string Decode(Stream stream)
    {
        using var reader = new StreamReader(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            detectEncodingFromByteOrderMarks: true, bufferSize: 4096, leaveOpen: true);
        var text = reader.ReadToEnd();
        return text.Length > 0 && text[0] == '\uFEFF' ? text[1..] : text;
    }

    private static char DetectDelimiter(string text)
    {
        var counts = new Dictionary<char, int>();
        foreach (var delimiter in Delimiters) counts[delimiter] = 0;

        var inQuotes = false;
        var atFieldStart = true;
        var records = 0;

        for (var index = 0; index < text.Length; index++)
        {
            var current = text[index];

            if (inQuotes)
            {
                if (current != '"') continue;
                if (index + 1 < text.Length && text[index + 1] == '"') { index++; continue; }
                inQuotes = false;
                continue;
            }

            if (current == '"' && atFieldStart)
            {
                inQuotes = true;
                atFieldStart = false;
                continue;
            }

            if (current == '\r' || current == '\n')
            {
                if (current == '\r' && index + 1 < text.Length && text[index + 1] == '\n') index++;
                records++;
                atFieldStart = true;
                if (records >= DetectionRecords) break;
                continue;
            }

            if (counts.ContainsKey(current))
            {
                counts[current]++;
                atFieldStart = true;
                continue;
            }

            atFieldStart = false;
        }

        var best = Delimiters[0];
        foreach (var delimiter in Delimiters)
        {
            if (counts[delimiter] > counts[best]) best = delimiter;
        }

        return counts[best] == 0 ? ',' : best;
    }

    private static List<IReadOnlyList<string>> Parse(string text, char delimiter)
    {
        var records = new List<IReadOnlyList<string>>();
        var fields = new List<string>();
        var field = new StringBuilder();
        var inQuotes = false;
        var atFieldStart = true;

        void EndField()
        {
            fields.Add(field.ToString());
            field.Clear();
            atFieldStart = true;
        }

        for (var index = 0; index < text.Length; index++)
        {
            var current = text[index];

            if (inQuotes)
            {
                if (current != '"') { field.Append(current); continue; }
                if (index + 1 < text.Length && text[index + 1] == '"') { field.Append('"'); index++; continue; }
                inQuotes = false;
                continue;
            }

            if (current == '"' && atFieldStart)
            {
                inQuotes = true;
                atFieldStart = false;
                continue;
            }

            if (current == delimiter)
            {
                EndField();
                continue;
            }

            if (current == '\r' || current == '\n')
            {
                if (current == '\r' && index + 1 < text.Length && text[index + 1] == '\n') index++;
                EndField();
                records.Add(fields);
                fields = new List<string>();
                continue;
            }

            field.Append(current);
            atFieldStart = false;
        }

        if (fields.Count > 0 || field.Length > 0)
        {
            EndField();
            records.Add(fields);
        }

        return records;
    }
}
