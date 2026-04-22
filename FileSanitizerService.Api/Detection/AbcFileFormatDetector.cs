using FileSanitizerService.Api.Abc;
using FileSanitizerService.Api.Contracts;
using FileSanitizerService.Api.Models;

namespace FileSanitizerService.Api.Detection;

public sealed class AbcFileFormatDetector : IFileFormatDetector
{
    public const string AbcFormatId = "ABC";

    public string FormatId => AbcFormatId;

    public FileFormatDetectionResult Detect(ReadOnlySpan<byte> content)
    {
        return AbcFileParser.TryParse(content, out _)
            ? FileFormatDetectionResult.Matched(FormatId)
            : FileFormatDetectionResult.NotMatched(FormatId);
    }
}
