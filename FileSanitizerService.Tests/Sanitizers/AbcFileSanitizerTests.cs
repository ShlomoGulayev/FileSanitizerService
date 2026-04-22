using System.Text;
using FileSanitizerService.Api.Exceptions;
using FileSanitizerService.Api.Sanitizers;

namespace FileSanitizerService.Tests.Sanitizers;

public sealed class AbcFileSanitizerTests
{
    private readonly AbcFileSanitizer _sanitizer = new();

    [Fact]
    public void Sanitize_BenignFile_ReturnsUnchangedContent()
    {
        var input = Encoding.ASCII.GetBytes("123A1CA3CA7CA2CA5C789");

        var result = _sanitizer.Sanitize(input);

        Assert.False(result.IsModified);
        Assert.Equal("123A1CA3CA7CA2CA5C789", Encoding.ASCII.GetString(result.Content));
    }

    [Fact]
    public void Sanitize_MaliciousFile_ReplacesBadBlockWithA255C()
    {
        var input = Encoding.ASCII.GetBytes("123A1CA3CAFC789");

        var result = _sanitizer.Sanitize(input);

        Assert.True(result.IsModified);
        Assert.Equal("123A1CA3CA255C789", Encoding.ASCII.GetString(result.Content));
    }

    [Fact]
    public void Sanitize_InvalidHeader_ThrowsInvalidFileFormatException()
    {
        var invalid = Encoding.ASCII.GetBytes("124A1C789");

        Assert.Throws<InvalidFileFormatException>(() => _sanitizer.Sanitize(invalid));
    }

    [Fact]
    public void Sanitize_InvalidFooter_ThrowsInvalidFileFormatException()
    {
        var invalid = Encoding.ASCII.GetBytes("123A1C788");

        Assert.Throws<InvalidFileFormatException>(() => _sanitizer.Sanitize(invalid));
    }

    [Fact]
    public void Sanitize_MultipleMaliciousBlocks_ReplacesEachBadBlock()
    {
        var input = Encoding.ASCII.GetBytes("123A0CAFCAXC789");

        var result = _sanitizer.Sanitize(input);

        Assert.True(result.IsModified);
        Assert.Equal("123A255CA255CA255C789", Encoding.ASCII.GetString(result.Content));
    }

    [Fact]
    public void Sanitize_MalformedBody_ThrowsInvalidFileFormatException()
    {
        // Malformed policy: body must be complete 3-byte A*C blocks. Partial/trailing bytes are invalid.
        var invalid = Encoding.ASCII.GetBytes("123A1CA2CXC789");

        Assert.Throws<InvalidFileFormatException>(() => _sanitizer.Sanitize(invalid));
    }
}
