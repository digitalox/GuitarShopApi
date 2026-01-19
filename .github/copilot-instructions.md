# GitHub Copilot / AI Agent Instructions for GuitarShopApi

This project is a minimal ASP.NET Core Web API (single-project) scaffold. The goal of these instructions is to help AI coding agents become productive quickly by describing the architecture, developer workflows, conventions, and important files.

## Big picture
- Single project: `GuitarShopApi.csproj` targets .NET 10 and uses minimal APIs in `Program.cs`.
- No controllers, persistence layer, or external services are present in this repo — it's a lightweight API demo scaffold.
- OpenAPI support is added via `Microsoft.AspNetCore.OpenApi` (see `Program.cs` for `AddOpenApi()` / `MapOpenApi()`).

## Key files
- `Program.cs`: main app entry. Minimal API route definitions (example: `/weatherforecast`).
- `GuitarShopApi.csproj`: SDK, target framework, and NuGet references.
- `appsettings.json` / `appsettings.Development.json`: config and logging.
- `Properties/launchSettings.json`: local debug URLs and environment profiles.
- `README.MD`: tiny repo readme (entry point for humans).

## Recommended developer workflows (commands)
- Build:
```bash
dotnet build
```
- Run (development profile, opens HTTPS/HTTP endpoints per `launchSettings.json`):
```powershell
# $Env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run
```
- Run with explicit URLs (useful in CI / containers):
```bash
dotnet run --urls "https://localhost:7137;http://localhost:5201"
```
- Restore packages (if needed):
```bash
dotnet restore
```

Notes: The project uses implicit usings and nullable reference types. Tests and additional projects are not present.

## Patterns & conventions specific to this repo
- Minimal API pattern: routes and small record types are defined inline in `Program.cs` (see `WeatherForecast` record).
- OpenAPI wiring is conditional on the Development environment: `if (app.Environment.IsDevelopment()) { app.MapOpenApi(); }`.
- This repo treats configuration as small JSON files in the project root; no hierarchical or secret store integration is present.

## Integration points / dependencies
- NuGet: `Microsoft.AspNetCore.OpenApi` (v10.x) — used for OpenAPI generation.
- Runtime: .NET 10 (net10.0). Ensure CI/runners use SDK >= .NET 10.
- No database, message bus, or external APIs are referenced in source; if adding them, update this file with connection settings and startup wiring.

## When making code changes, be mindful of
- Keep the minimal API style consistent: add small route handlers to `Program.cs` unless the change requires more structure (then add a new folder/project and update `GuitarShopApi.csproj`).
- Update `appsettings*.json` for environment-specific configuration; do not hardcode secrets.
- If adding packages, add them to `GuitarShopApi.csproj` and run `dotnet restore`.

## Quick examples (from this repo)
- Weather endpoint (in `Program.cs`): demonstrates the inline route + small `record` DTO pattern.
- OpenAPI: `builder.Services.AddOpenApi()` + `app.MapOpenApi()` is the pattern for enabling docs in development.

## Questions for maintainers (if you need clarification)
- Is this intended as a learning/demo scaffold or the start of a production API?
- Preferred structure if we grow beyond a single-file minimal API (suggested: add `Controllers/` or `Api/` folder and consider splitting into multiple projects).

---
If anything here is unclear or you want different emphasis (more on testing, CI, or adding persistence), tell me which areas to expand.
