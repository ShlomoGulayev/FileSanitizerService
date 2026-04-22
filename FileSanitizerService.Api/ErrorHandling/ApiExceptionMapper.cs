using FileSanitizerService.Api.Exceptions;
using FileSanitizerService.Api.Models;

namespace FileSanitizerService.Api.ErrorHandling;

public static class ApiExceptionMapper
{
    public static (int StatusCode, ApiErrorResponse Response) Map(Exception exception, string traceId)
    {
        return exception switch
        {
            UnsupportedFileFormatException unsupported => (
                StatusCodes.Status415UnsupportedMediaType,
                new ApiErrorResponse(
                    Code: "unsupported_format",
                    Message: unsupported.Message,
                    TraceId: traceId)),

            InvalidFileFormatException invalidFile => (
                StatusCodes.Status400BadRequest,
                new ApiErrorResponse(
                    Code: "invalid_file_content",
                    Message: invalidFile.Message,
                    TraceId: traceId)),

            _ => (
                StatusCodes.Status500InternalServerError,
                new ApiErrorResponse(
                    Code: "internal_server_error",
                    Message: "An unexpected error occurred while processing the request.",
                    TraceId: traceId))
        };
    }
}
