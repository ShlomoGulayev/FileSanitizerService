# Build and test stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY FileSanitizerService.sln ./
COPY FileSanitizerService.Api/FileSanitizerService.Api.csproj FileSanitizerService.Api/
COPY FileSanitizerService.Tests/FileSanitizerService.Tests.csproj FileSanitizerService.Tests/
RUN dotnet restore FileSanitizerService.sln

COPY FileSanitizerService.Api/. FileSanitizerService.Api/
COPY FileSanitizerService.Tests/. FileSanitizerService.Tests/

RUN dotnet test FileSanitizerService.Tests/FileSanitizerService.Tests.csproj -c Release --no-restore
RUN dotnet publish FileSanitizerService.Api/FileSanitizerService.Api.csproj -c Release -o /app/publish /p:UseAppHost=false --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Use the non-root user provided by the .NET runtime image.
USER $APP_UID

ENTRYPOINT ["dotnet", "FileSanitizerService.Api.dll"]
