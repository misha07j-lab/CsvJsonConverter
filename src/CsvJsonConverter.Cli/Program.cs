using CsvJsonConverter.Cli;
using CsvJsonConverter.Core.Converters;
using CsvJsonConverter.Core.Exceptions;

try
{
    var parsed = ArgumentParser.Parse(args);

    if (parsed.ShowHelp)
    {
        HelpPrinter.Print();
        return ExitCodes.Success;
    }

    if (parsed.ShowVersion)
    {
        VersionPrinter.Print();
        return ExitCodes.Success;
    }

    var converter = new CsvToJsonConverter();
    converter.Convert(parsed.Options!);

    Console.WriteLine("Conversion completed.");
    return ExitCodes.Success;
}
catch (FileNotFoundException ex)
{
    Console.Error.WriteLine($"File not found: {ex.FileName ?? ex.Message}");
    return ExitCodes.FileNotFound;
}
catch (ArgumentException ex)
{
    Console.Error.WriteLine($"Invalid arguments: {ex.Message}");
    Console.Error.WriteLine("Use --help to see usage.");
    return ExitCodes.InvalidArguments;
}
catch (CsvJsonConverterException ex)
{
    Console.Error.WriteLine($"Processing error: {ex.Message}");
    return ExitCodes.ProcessingError;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Unhandled error: {ex.Message}");
    return ExitCodes.UnhandledException;
}