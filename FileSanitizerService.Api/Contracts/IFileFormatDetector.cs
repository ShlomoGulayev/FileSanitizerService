using FileSanitizerService.Api.Models;

namespace FileSanitizerService.Api.Contracts;

public interface IFileFormatDetector
{
    string FormatId { get; }

    FileFormatDetectionResult Detect(ReadOnlySpan<byte> content);
}
