namespace FileSanitizerService.Api.Exceptions;

public sealed class UnsupportedFileFormatException : Exception
{
    public UnsupportedFileFormatException(string message)
        : base(message)
    {
    }
}
