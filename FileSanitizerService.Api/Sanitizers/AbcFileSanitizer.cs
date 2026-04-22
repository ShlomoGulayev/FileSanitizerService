using FileSanitizerService.Api.Abc;
using FileSanitizerService.Api.Contracts;
using FileSanitizerService.Api.Detection;
using FileSanitizerService.Api.Exceptions;
using FileSanitizerService.Api.Models;

namespace FileSanitizerService.Api.Sanitizers;

public sealed class AbcFileSanitizer : IFileSanitizer
{
    private static readonly byte[] SanitizedBlock = "A255C"u8.ToArray();

    public string FormatId => AbcFileFormatDetector.AbcFormatId;

    public SanitizationResult Sanitize(ReadOnlySpan<byte> content)
    {
        if (!AbcFileParser.TryParse(content, out var middleBytes))
        {
            throw new InvalidFileFormatException("The uploaded file is not a valid ABC file.");
        }

        var output = new List<byte>(content.Length + middleBytes.Count * 2);
        var isModified = false;

        output.AddRange(AbcFileParser.Header);

        foreach (var middleByte in middleBytes)
        {
            if (AbcFileParser.IsBenignMiddleByte(middleByte))
            {
                output.Add((byte)'A');
                output.Add(middleByte);
                output.Add((byte)'C');
                continue;
            }

            output.AddRange(SanitizedBlock);
            isModified = true;
        }

        output.AddRange(AbcFileParser.Footer);

        return new SanitizationResult(output.ToArray(), isModified);
    }
}
