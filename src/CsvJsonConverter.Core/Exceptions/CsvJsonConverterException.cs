namespace CsvJsonConverter.Core.Exceptions;

public class CsvJsonConverterException : Exception
{
    public CsvJsonConverterException(string message) : base(message) { }
    public CsvJsonConverterException(string message, Exception inner) : base(message, inner) { }
}