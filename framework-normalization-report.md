# Framework Normalization Report

## Objective
Downgrade all backend components from .NET 10 to .NET 9 to strictly comply with the project requirement specified in `GEMINI.md`.

## Actions Taken
- Updated 15 `.csproj` files: changed `TargetFramework` from `net10.0` to `net9.0`.
- Normalized Microsoft-related NuGet packages from version `10.0.x` to `9.0.0`.
- Updated 8 `Dockerfile`s: changed base and SDK images from `10.0` to `9.0`.
- Updated `docker-compose.yml` environment (inherited via Dockerfiles).

## Status
- **Target Framework**: `net9.0` (Confirmed)
- **Restore Status**: Success
- **Build Status**: Success
