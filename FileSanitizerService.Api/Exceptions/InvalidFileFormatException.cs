namespace FileSanitizerService.Api.Exceptions;

public sealed class InvalidFileFormatException : Exception
{
    public InvalidFileFormatException(string message)
        : base(message)
    {
    }
}
