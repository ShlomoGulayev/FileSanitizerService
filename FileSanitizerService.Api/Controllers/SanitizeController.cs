using FileSanitizerService.Api.Contracts;
using FileSanitizerService.Api.Models;
using FileSanitizerService.Api.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FileSanitizerService.Api.Controllers;

[ApiController]
[Route("")]
public sealed class SanitizeController : ControllerBase
{
    private readonly ISanitizationOrchestrator _sanitizationOrchestrator;
    private readonly FileUploadOptions _uploadOptions;

    public SanitizeController(
        ISanitizationOrchestrator sanitizationOrchestrator,
        IOptions<FileUploadOptions> uploadOptions)
    {
        _sanitizationOrchestrator = sanitizationOrchestrator;
        _uploadOptions = uploadOptions.Value;
    }

    [HttpPost("sanitize")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status415UnsupportedMediaType)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Sanitize([FromForm] SanitizeFileRequest request, CancellationToken cancellationToken)
    {
        var file = request.UploadedFile;

        if (file is null)
        {
            return BuildErrorResponse(
                StatusCodes.Status400BadRequest,
                "invalid_request",
                "A file is required.",
                new Dictionary<string, string[]>
                {
                    ["uploadedFile"] = ["A file is required."]
                });
        }

        if (file.Length == 0)
        {
            return BuildErrorResponse(
                StatusCodes.Status400BadRequest,
                "invalid_request",
                "The uploaded file is empty.",
                new Dictionary<string, string[]>
                {
                    ["uploadedFile"] = ["The uploaded file is empty."]
                });
        }

        if (file.Length > _uploadOptions.MaxFileSizeBytes)
        {
            return BuildErrorResponse(
                StatusCodes.Status400BadRequest,
                "file_too_large",
                $"The uploaded file exceeds the maximum allowed size of {_uploadOptions.MaxFileSizeBytes} bytes.",
                new Dictionary<string, string[]>
                {
                    ["uploadedFile"] = ["The uploaded file is too large."]
                });
        }

        var result = await _sanitizationOrchestrator.SanitizeAsync(file, cancellationToken);
        return File(result.Content, "application/octet-stream", result.FileName);
    }

    private ObjectResult BuildErrorResponse(
        int statusCode,
        string code,
        string message,
        IReadOnlyDictionary<string, string[]>? errors = null)
    {
        var response = new ApiErrorResponse(
            code,
            message,
            HttpContext.TraceIdentifier,
            errors);

        return StatusCode(statusCode, response);
    }
}
