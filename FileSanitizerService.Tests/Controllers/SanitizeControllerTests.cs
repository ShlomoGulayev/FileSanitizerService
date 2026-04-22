using System.Text;
using FileSanitizerService.Api.Controllers;
using FileSanitizerService.Api.Contracts;
using FileSanitizerService.Api.Models;
using FileSanitizerService.Api.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FileSanitizerService.Tests.Controllers;

public sealed class SanitizeControllerTests
{
    [Fact]
    public async Task Sanitize_MissingFile_ReturnsBadRequest()
    {
        var controller = CreateController(new StubOrchestrator(), maxFileSizeBytes: 1024);

        var result = await controller.Sanitize(new SanitizeFileRequest(), CancellationToken.None);

        var badRequest = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequest.StatusCode);
        var body = Assert.IsType<ApiErrorResponse>(badRequest.Value);
        Assert.Equal("invalid_request", body.Code);
    }

    [Fact]
    public async Task Sanitize_TooLargeFile_ReturnsBadRequest()
    {
        var controller = CreateController(new StubOrchestrator(), maxFileSizeBytes: 2);
        var file = BuildFormFile("sample.abc", "123A1C789");

        var result = await controller.Sanitize(new SanitizeFileRequest { UploadedFile = file }, CancellationToken.None);

        var badRequest = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequest.StatusCode);
        var body = Assert.IsType<ApiErrorResponse>(badRequest.Value);
        Assert.Equal("file_too_large", body.Code);
    }

    [Fact]
    public async Task Sanitize_ValidFile_DelegatesToOrchestrator()
    {
        var orchestrator = new StubOrchestrator();
        var controller = CreateController(orchestrator, maxFileSizeBytes: 1024);
        var file = BuildFormFile("sample.abc", "123A1C789");

        var result = await controller.Sanitize(new SanitizeFileRequest { UploadedFile = file }, CancellationToken.None);

        var fileResult = Assert.IsType<FileContentResult>(result);
        Assert.Equal("sample.sanitized.abc", fileResult.FileDownloadName);
        Assert.True(orchestrator.WasCalled);
    }

    private static SanitizeController CreateController(ISanitizationOrchestrator orchestrator, long maxFileSizeBytes)
    {
        var options = Options.Create(new FileUploadOptions { MaxFileSizeBytes = maxFileSizeBytes });
        var controller = new SanitizeController(orchestrator, options)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };

        return controller;
    }

    private static IFormFile BuildFormFile(string fileName, string content)
    {
        var bytes = Encoding.ASCII.GetBytes(content);
        var stream = new MemoryStream(bytes);
        return new FormFile(stream, 0, stream.Length, "uploadedFile", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = "application/octet-stream"
        };
    }

    private sealed class StubOrchestrator : ISanitizationOrchestrator
    {
        public bool WasCalled { get; private set; }

        public Task<SanitizedFileResult> SanitizeAsync(IFormFile file, CancellationToken cancellationToken)
        {
            WasCalled = true;
            return Task.FromResult(new SanitizedFileResult(
                Content: Encoding.ASCII.GetBytes("123A1C789"),
                FileName: "sample.sanitized.abc",
                ContentType: "application/octet-stream",
                FormatId: "ABC",
                IsModified: false));
        }
    }
}
