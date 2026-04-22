namespace FileSanitizerService.Api.Models;

public sealed record SanitizationResult(byte[] Content, bool IsModified);
