namespace CsvJsonConverter.Cli;

public static class HelpPrinter
{
    public static void Print()
    {
        Console.WriteLine("CsvJsonConverter");
        Console.WriteLine();
        Console.WriteLine("Usage:");
        Console.WriteLine("  CsvJsonConverter --input <file.csv> --output <file.json> [options]");
        Console.WriteLine();
        Console.WriteLine("Required:");
        Console.WriteLine("  --input       Path to input CSV file");
        Console.WriteLine("  --output      Path to output JSON file");
        Console.WriteLine();
        Console.WriteLine("Options:");
        Console.WriteLine("  --delimiter   CSV delimiter character (default: ,)");
        Console.WriteLine("  --no-header   Treat first row as data (default: header is present)");
        Console.WriteLine("  --compact     Output compact JSON (no indentation)");
        Console.WriteLine("  --help        Show help");
        Console.WriteLine("  --version     Show version");
        Console.WriteLine();
        Console.WriteLine("Exit codes:");
        Console.WriteLine($"  {ExitCodes.Success}  Success");
        Console.WriteLine($"  {ExitCodes.InvalidArguments}  Invalid arguments");
        Console.WriteLine($"  {ExitCodes.FileNotFound}  File not found");
        Console.WriteLine($"  {ExitCodes.ProcessingError}  Processing error");
        Console.WriteLine($"  {ExitCodes.UnhandledException}  Unhandled exception");
    }
}