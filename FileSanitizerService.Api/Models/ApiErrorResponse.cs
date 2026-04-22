namespace FileSanitizerService.Api.Models;

public sealed record ApiErrorResponse(
    string Code,
    string Message,
    string TraceId,
    IReadOnlyDictionary<string, string[]>? Errors = null);
