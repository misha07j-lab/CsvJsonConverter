using CsvJsonConverter.Core.Models;

namespace CsvJsonConverter.Cli;

public static class ArgumentParser
{
    public sealed record ParseResult(
        ConversionOptions? Options,
        bool ShowHelp,
        bool ShowVersion);

    public static ParseResult Parse(string[] args)
    {
        if (args.Length == 0)
            return new ParseResult(null, ShowHelp: true, ShowVersion: false);

        string? input = null;
        string? output = null;

        bool indented = true;
        bool hasHeader = true;
        char delimiter = ',';

        bool showHelp = false;
        bool showVersion = false;

        for (int i = 0; i < args.Length; i++)
        {
            var a = args[i];

            switch (a)
            {
                case "--help":
                case "-h":
                    showHelp = true;
                    break;

                case "--version":
                case "-v":
                    showVersion = true;
                    break;

                case "--input":
                    input = ReadValue(args, ref i, "--input");
                    break;

                case "--output":
                    output = ReadValue(args, ref i, "--output");
                    break;

                case "--compact":
                    indented = false;
                    break;

                case "--no-header":
                    hasHeader = false;
                    break;

                case "--delimiter":
                    var d = ReadValue(args, ref i, "--delimiter");
                    if (d.Length != 1)
                        throw new ArgumentException("Delimiter must be a single character.");
                    delimiter = d[0];
                    break;

                default:
                    throw new ArgumentException($"Unknown argument: {a}");
            }
        }

        if (showHelp || showVersion)
            return new ParseResult(null, showHelp, showVersion);

        if (string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(output))
            throw new ArgumentException("Both --input and --output are required.");

        var options = new ConversionOptions
        {
            InputPath = input,
            OutputPath = output,
            Indented = indented,
            HasHeader = hasHeader,
            Delimiter = delimiter
        };

        return new ParseResult(options, false, false);
    }

    private static string ReadValue(string[] args, ref int i, string key)
    {
        if (i + 1 >= args.Length)
            throw new ArgumentException($"Missing value for {key}.");
        i++;
        return args[i];
    }
}