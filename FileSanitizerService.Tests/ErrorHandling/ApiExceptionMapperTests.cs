using FileSanitizerService.Api.ErrorHandling;
using FileSanitizerService.Api.Exceptions;
using Microsoft.AspNetCore.Http;

namespace FileSanitizerService.Tests.ErrorHandling;

public sealed class ApiExceptionMapperTests
{
    [Fact]
    public void Map_UnsupportedFileFormat_Returns415()
    {
        var ex = new UnsupportedFileFormatException("unsupported");

        var mapped = ApiExceptionMapper.Map(ex, "trace-1");

        Assert.Equal(StatusCodes.Status415UnsupportedMediaType, mapped.StatusCode);
        Assert.Equal("unsupported_format", mapped.Response.Code);
    }

    [Fact]
    public void Map_InvalidFileFormat_Returns400()
    {
        var ex = new InvalidFileFormatException("invalid");

        var mapped = ApiExceptionMapper.Map(ex, "trace-2");

        Assert.Equal(StatusCodes.Status400BadRequest, mapped.StatusCode);
        Assert.Equal("invalid_file_content", mapped.Response.Code);
    }

    [Fact]
    public void Map_UnexpectedException_Returns500()
    {
        var ex = new Exception("boom");

        var mapped = ApiExceptionMapper.Map(ex, "trace-3");

        Assert.Equal(StatusCodes.Status500InternalServerError, mapped.StatusCode);
        Assert.Equal("internal_server_error", mapped.Response.Code);
    }
}
