namespace CsvJsonConverter.Core.Models;

public sealed class ConversionOptions
{
    public string InputPath { get; init; } = string.Empty;
    public string OutputPath { get; init; } = string.Empty;

    public bool Indented { get; init; } = true;

    public char Delimiter { get; init; } = ',';

    public bool HasHeader { get; init; } = true;
}