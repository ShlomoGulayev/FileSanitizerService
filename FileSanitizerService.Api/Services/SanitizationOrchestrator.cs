using FileSanitizerService.Api.Contracts;
using FileSanitizerService.Api.Detection;
using FileSanitizerService.Api.Exceptions;
using FileSanitizerService.Api.Models;

namespace FileSanitizerService.Api.Services;

public sealed class SanitizationOrchestrator : ISanitizationOrchestrator
{
    private readonly IReadOnlyList<IFileFormatDetector> _detectors;
    private readonly IReadOnlyDictionary<string, IFileSanitizer> _sanitizers;

    public SanitizationOrchestrator(
        IEnumerable<IFileFormatDetector> detectors,
        IEnumerable<IFileSanitizer> sanitizers)
    {
        _detectors = detectors.ToList();
        _sanitizers = sanitizers.ToDictionary(s => s.FormatId, StringComparer.OrdinalIgnoreCase);
    }

    public async Task<SanitizedFileResult> SanitizeAsync(IFormFile file, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(file);

        await using var inputStream = file.OpenReadStream();
        await using var ms = new MemoryStream();
        await inputStream.CopyToAsync(ms, cancellationToken);
        var bytes = ms.ToArray();

        var detectionResult = _detectors
            .Select(detector => detector.Detect(bytes))
            .FirstOrDefault(result => result.IsMatch);

        if (detectionResult is null)
        {
            throw new UnsupportedFileFormatException("File format is not supported or is invalid.");
        }

        if (!_sanitizers.TryGetValue(detectionResult.FormatId, out var sanitizer))
        {
            throw new InvalidOperationException($"No sanitizer registered for format '{detectionResult.FormatId}'.");
        }

        var sanitized = sanitizer.Sanitize(bytes);

        var outputFileName = BuildSanitizedFileName(file.FileName, detectionResult.FormatId);

        return new SanitizedFileResult(
            sanitized.Content,
            outputFileName,
            "application/octet-stream",
            detectionResult.FormatId,
            sanitized.IsModified);
    }

    private static string BuildSanitizedFileName(string originalFileName, string formatId)
    {
        var safeOriginal = string.IsNullOrWhiteSpace(originalFileName)
            ? "uploaded-file"
            : Path.GetFileName(originalFileName);

        var nameWithoutExtension = Path.GetFileNameWithoutExtension(safeOriginal);
        if (string.IsNullOrWhiteSpace(nameWithoutExtension))
        {
            nameWithoutExtension = "uploaded-file";
        }

        var sanitizedExtension = formatId.Equals(AbcFileFormatDetector.AbcFormatId, StringComparison.OrdinalIgnoreCase)
            ? ".abc"
            : Path.GetExtension(safeOriginal);

        if (string.IsNullOrWhiteSpace(sanitizedExtension))
        {
            sanitizedExtension = ".bin";
        }

        return $"{nameWithoutExtension}.sanitized{sanitizedExtension}";
    }
}
