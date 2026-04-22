using System.Text;
using FileSanitizerService.Api.Contracts;
using FileSanitizerService.Api.Exceptions;
using FileSanitizerService.Api.Models;
using FileSanitizerService.Api.Services;
using Microsoft.AspNetCore.Http;

namespace FileSanitizerService.Tests.Services;

public sealed class SanitizationOrchestratorTests
{
    [Fact]
    public async Task SanitizeAsync_UnsupportedFormat_ThrowsUnsupportedFileFormatException()
    {
        var orchestrator = new SanitizationOrchestrator(
            detectors: [new NeverMatchingDetector("ABC")],
            sanitizers: [new PassThroughSanitizer("ABC")]);

        var file = BuildFormFile("invalid.bin", "not-abc");

        await Assert.ThrowsAsync<UnsupportedFileFormatException>(() => orchestrator.SanitizeAsync(file, CancellationToken.None));
    }

    [Fact]
    public async Task SanitizeAsync_MatchingDetector_UsesCorrespondingSanitizer()
    {
        var orchestrator = new SanitizationOrchestrator(
            detectors: [new AlwaysMatchingDetector("ABC")],
            sanitizers: [new PassThroughSanitizer("ABC")]);

        var file = BuildFormFile("sample.abc", "123A1C789");

        var result = await orchestrator.SanitizeAsync(file, CancellationToken.None);

        Assert.Equal("ABC", result.FormatId);
        Assert.Equal("sample.sanitized.abc", result.FileName);
        Assert.Equal("123A1C789", Encoding.ASCII.GetString(result.Content));
    }

    [Fact]
    public async Task SanitizeAsync_OriginalFileHasDifferentExtension_UsesFormatExtension()
    {
        var orchestrator = new SanitizationOrchestrator(
            detectors: [new AlwaysMatchingDetector("ABC")],
            sanitizers: [new PassThroughSanitizer("ABC")]);

        var file = BuildFormFile("my-input.txt", "123A1C789");

        var result = await orchestrator.SanitizeAsync(file, CancellationToken.None);

        Assert.Equal("my-input.sanitized.abc", result.FileName);
    }

    [Fact]
    public async Task SanitizeAsync_MissingSanitizerForDetectedFormat_ThrowsInvalidOperationException()
    {
        var orchestrator = new SanitizationOrchestrator(
            detectors: [new AlwaysMatchingDetector("XYZ")],
            sanitizers: [new PassThroughSanitizer("ABC")]);

        var file = BuildFormFile("sample.xyz", "payload");

        await Assert.ThrowsAsync<InvalidOperationException>(() => orchestrator.SanitizeAsync(file, CancellationToken.None));
    }

    [Fact]
    public async Task SanitizeAsync_EmptyFileName_FallsBackToSafeDefaultName()
    {
        var orchestrator = new SanitizationOrchestrator(
            detectors: [new AlwaysMatchingDetector("ABC")],
            sanitizers: [new PassThroughSanitizer("ABC")]);

        var file = BuildFormFile(string.Empty, "123A1C789");

        var result = await orchestrator.SanitizeAsync(file, CancellationToken.None);

        Assert.Equal("uploaded-file.sanitized.abc", result.FileName);
    }

    private static IFormFile BuildFormFile(string fileName, string content)
    {
        var bytes = Encoding.ASCII.GetBytes(content);
        var stream = new MemoryStream(bytes);
        return new FormFile(stream, 0, stream.Length, "file", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = "application/octet-stream"
        };
    }

    private sealed class NeverMatchingDetector(string formatId) : IFileFormatDetector
    {
        public string FormatId { get; } = formatId;

        public FileFormatDetectionResult Detect(ReadOnlySpan<byte> content)
            => FileFormatDetectionResult.NotMatched(FormatId);
    }

    private sealed class AlwaysMatchingDetector(string formatId) : IFileFormatDetector
    {
        public string FormatId { get; } = formatId;

        public FileFormatDetectionResult Detect(ReadOnlySpan<byte> content)
            => FileFormatDetectionResult.Matched(FormatId);
    }

    private sealed class PassThroughSanitizer(string formatId) : IFileSanitizer
    {
        public string FormatId { get; } = formatId;

        public SanitizationResult Sanitize(ReadOnlySpan<byte> content)
        {
            return new SanitizationResult(content.ToArray(), false);
        }
    }
}
