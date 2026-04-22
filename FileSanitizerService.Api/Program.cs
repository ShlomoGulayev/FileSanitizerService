using FileSanitizerService.Api.Contracts;
using FileSanitizerService.Api.Detection;
using FileSanitizerService.Api.ErrorHandling;
using FileSanitizerService.Api.Models;
using FileSanitizerService.Api.Options;
using FileSanitizerService.Api.Sanitizers;
using FileSanitizerService.Api.Services;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.Configure<FileUploadOptions>(
    builder.Configuration.GetSection(FileUploadOptions.SectionName));

builder.Services.AddScoped<ISanitizationOrchestrator, SanitizationOrchestrator>();
builder.Services.AddSingleton<IFileFormatDetector, AbcFileFormatDetector>();
builder.Services.AddSingleton<IFileSanitizer, AbcFileSanitizer>();

var app = builder.Build();

app.UseExceptionHandler(exceptionHandlerApp =>
{
    exceptionHandlerApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerPathFeature>()?.Error;
        var mapped = exception is null
            ? (
                StatusCode: StatusCodes.Status500InternalServerError,
                Response: new ApiErrorResponse(
                    Code: "internal_server_error",
                    Message: "An unexpected error occurred while processing the request.",
                    TraceId: context.TraceIdentifier))
            : ApiExceptionMapper.Map(exception, context.TraceIdentifier);

        context.Response.StatusCode = mapped.StatusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(mapped.Response);
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
