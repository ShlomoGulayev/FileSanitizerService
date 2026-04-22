namespace FileSanitizerService.Api.Models;

public sealed record FileFormatDetectionResult(bool IsMatch, string FormatId)
{
    public static FileFormatDetectionResult Matched(string formatId) => new(true, formatId);

    public static FileFormatDetectionResult NotMatched(string formatId) => new(false, formatId);
}
