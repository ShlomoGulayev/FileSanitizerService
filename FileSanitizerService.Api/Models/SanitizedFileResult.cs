namespace FileSanitizerService.Api.Models;

public sealed record SanitizedFileResult(
    byte[] Content,
    string FileName,
    string ContentType,
    string FormatId,
    bool IsModified);
