# Docker Compatibility Report

## Images
- **Build SDK**: `mcr.microsoft.com/dotnet/sdk:10.0`
- **Runtime**: `mcr.microsoft.com/dotnet/aspnet:10.0`

## Configuration
- `docker-compose.yml` is fully compatible with the new images.
- Multi-stage builds successfully restore and build `net10.0` targets.
