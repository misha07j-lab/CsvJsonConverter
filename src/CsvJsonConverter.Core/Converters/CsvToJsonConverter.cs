using CsvJsonConverter.Core.Exceptions;
using CsvJsonConverter.Core.Models;
using System.Text.Json;

namespace CsvJsonConverter.Core.Converters;

public sealed class CsvToJsonConverter
{
    public void Convert(ConversionOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.InputPath))
            throw new CsvJsonConverterException("Input path is empty.");

        if (string.IsNullOrWhiteSpace(options.OutputPath))
            throw new CsvJsonConverterException("Output path is empty.");

        if (!File.Exists(options.InputPath))
            throw new FileNotFoundException("Input file not found.", options.InputPath);

        try
        {
            var lines = File.ReadAllLines(options.InputPath);

            if (lines.Length == 0)
                throw new CsvJsonConverterException("Input CSV is empty.");

            int startIndex = 0;

            string[] headers;
            if (options.HasHeader)
            {
                headers = SplitLine(lines[0], options.Delimiter);
                startIndex = 1;
            }
            else
            {
                var firstRow = SplitLine(lines[0], options.Delimiter);
                headers = Enumerable.Range(1, firstRow.Length).Select(i => $"col{i}").ToArray();
            }

            var rows = new List<Dictionary<string, string?>>();

            for (int i = startIndex; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                var values = SplitLine(lines[i], options.Delimiter);

                var obj = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
                for (int j = 0; j < headers.Length; j++)
                {
                    var value = j < values.Length ? values[j] : null;
                    obj[headers[j]] = value;
                }

                rows.Add(obj);
            }

            var json = JsonSerializer.Serialize(rows, new JsonSerializerOptions
            {
                WriteIndented = options.Indented
            });

            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(options.OutputPath))!);
            File.WriteAllText(options.OutputPath, json);
        }
        catch (CsvJsonConverterException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new CsvJsonConverterException("Conversion failed.", ex);
        }
    }

    private static string[] SplitLine(string line, char delimiter)
    {
        // v1.0.0: простой split. Для CSV с кавычками/экранированием — отдельный v1.1.x improvement.
        return line.Split(delimiter).Select(s => s.Trim()).ToArray();
    }
}