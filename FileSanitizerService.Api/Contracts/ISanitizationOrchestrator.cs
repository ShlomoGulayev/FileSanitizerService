using FileSanitizerService.Api.Models;
using Microsoft.AspNetCore.Http;

namespace FileSanitizerService.Api.Contracts;

public interface ISanitizationOrchestrator
{
    Task<SanitizedFileResult> SanitizeAsync(IFormFile file, CancellationToken cancellationToken);
}
