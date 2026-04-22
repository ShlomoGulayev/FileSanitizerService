# File Sanitizer Service

## Project Overview

File Sanitizer Service is an ASP.NET Core Web API microservice that detects a supported file format and returns a sanitized version of the uploaded file. The solution is implemented as a small, extensible backend service intended for a home-assignment submission.

## Assignment Summary

The service exposes a single endpoint, `POST /sanitize`, which accepts a file upload, detects whether the file matches a supported format, sanitizes malicious content when needed, and returns the sanitized file as a downloadable attachment.

The design separates format detection from sanitization and uses dependency injection so additional formats can be added later with minimal change to the existing flow.

## Supported Format

Currently implemented format:

- `ABC`

ABC rules:

- First 3 bytes must be `123`
- Last 3 bytes must be `789`
- The body must be composed of repeated 3-byte blocks in the form `A*C`
- A benign block has a middle byte from `1` to `9`
- A malicious block has any other middle byte and is replaced with `A255C`

Example:

- Input: `123A1CA3CAFC789`
- Output: `123A1CA3CA255C789`

## Architecture Overview

The solution is organized around three main responsibilities:

- `IFileFormatDetector`: determines whether a file matches a specific format
- `IFileSanitizer`: sanitizes a file for a specific format
- `ISanitizationOrchestrator`: detects the format first, then delegates to the appropriate sanitizer

For ABC, detection and sanitization are implemented in separate classes. This keeps the code aligned with SOLID principles, especially separation of concerns and open/closed design.

## API Endpoint

### `POST /sanitize`

Request:

- `Content-Type: multipart/form-data`
- Form field name: `uploadedFile`

Successful response:

- `200 OK`
- Returns the sanitized file as an attachment
- Output filename follows the pattern `originalname.sanitized.abc` when the detected format is ABC

Error responses:

- `400 Bad Request` for missing file, empty file, oversized file, or invalid file content
- `415 Unsupported Media Type` for unsupported file format
- `500 Internal Server Error` for unexpected server errors only

Error body format:

```json
{
  "code": "invalid_request",
  "message": "A file is required.",
  "traceId": "00-...",
  "errors": {
    "uploadedFile": ["A file is required."]
  }
}
```

## How Sanitization Works for ABC

The ABC parser validates the structure strictly before sanitization:

- Header and footer must match exactly
- Body length must align to full 3-byte blocks
- Each block must start with `A` and end with `C`

Once parsed, each block is evaluated:

- If the middle byte is `1` to `9`, the block is preserved
- Otherwise, the full block is replaced with `A255C`

Malformed content is treated as invalid input rather than partially sanitized.

## Run Locally

Requirements:

- .NET 8 SDK

Commands:

```bash
dotnet restore
dotnet build
dotnet run --project FileSanitizerService.Api
```

Default local URL:

- `http://localhost:5012`

Swagger is available in development at:

- `http://localhost:5012/swagger`

## Run Tests

```bash
dotnet test
```

## Build and Run with Docker

Build the image:

```bash
docker build -t file-sanitizer-service .
```

Run the container:

```bash
docker run --rm -p 8080:8080 file-sanitizer-service
```

Container URL:

- `http://localhost:8080/sanitize`

The Dockerfile uses a multi-stage build, runs tests during the build stage, and runs the final container as a non-root user.

## Sample Request and Response Behavior

`curl` example:

```bash
curl -X POST "http://localhost:5012/sanitize" \
  -F "uploadedFile=@sample.abc" \
  --output sample.sanitized.abc
```

Behavior:

- Valid ABC file: returns sanitized file attachment with `200 OK`
- Unsupported file: returns `415 Unsupported Media Type`
- Invalid or malformed ABC content: returns `400 Bad Request`

## Future Extensibility Notes

The current architecture is designed to support additional formats with minimal change:

- add a new detector implementing `IFileFormatDetector`
- add a new sanitizer implementing `IFileSanitizer`
- register both in dependency injection

The orchestrator does not need to change when a new file format is introduced, which keeps the solution easy to extend and easy to explain.
