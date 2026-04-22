using FileSanitizerService.Api.Models;

namespace FileSanitizerService.Api.Contracts;

public interface IFileSanitizer
{
    string FormatId { get; }

    SanitizationResult Sanitize(ReadOnlySpan<byte> content);
}
