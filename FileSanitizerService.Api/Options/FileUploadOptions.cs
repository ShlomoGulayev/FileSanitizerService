namespace FileSanitizerService.Api.Options;

public sealed class FileUploadOptions
{
    public const string SectionName = "FileUpload";

    public long MaxFileSizeBytes { get; init; } = 10 * 1024 * 1024;
}
