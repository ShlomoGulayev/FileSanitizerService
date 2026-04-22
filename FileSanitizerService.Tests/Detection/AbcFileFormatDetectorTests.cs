using System.Text;
using FileSanitizerService.Api.Detection;

namespace FileSanitizerService.Tests.Detection;

public sealed class AbcFileFormatDetectorTests
{
    private readonly AbcFileFormatDetector _detector = new();

    [Theory]
    [InlineData("123A1CA3CA7CA2CA5C789")]
    [InlineData("123A1CA3CAFC789")]
    [InlineData("123789")]
    public void Detect_ValidAbcStructure_ReturnsMatch(string content)
    {
        var bytes = Encoding.ASCII.GetBytes(content);

        var result = _detector.Detect(bytes);

        Assert.True(result.IsMatch);
        Assert.Equal(AbcFileFormatDetector.AbcFormatId, result.FormatId);
    }

    [Theory]
    [InlineData("124A1C789")]
    [InlineData("123A1C788")]
    [InlineData("123A1X789")]
    [InlineData("123A1CA2C7")]
    [InlineData("123A1CA2CC789")]
    public void Detect_InvalidAbcStructure_ReturnsNoMatch(string content)
    {
        var bytes = Encoding.ASCII.GetBytes(content);

        var result = _detector.Detect(bytes);

        Assert.False(result.IsMatch);
        Assert.Equal(AbcFileFormatDetector.AbcFormatId, result.FormatId);
    }
}
