using Microsoft.AspNetCore.Http;

namespace FileSanitizerService.Api.Models;

public sealed class SanitizeFileRequest
{
    public IFormFile? UploadedFile { get; init; }
}
