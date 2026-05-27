# Package Compatibility Report

## Microsoft Packages
- All `Microsoft.AspNetCore.*` and `Microsoft.Extensions.*` packages have been rolled back to version `9.0.0`.
- `Yarp.ReverseProxy` (2.3.0) is compatible with .NET 9.
- `Microsoft.AspNetCore.OpenApi` (9.0.0) is configured.

## Third-Party Packages
- `MediatR` (14.1.0) is compatible with .NET 9.
- `FluentValidation` (12.1.1) is compatible with .NET 9.
- `Serilog.AspNetCore` (9.0.0) is configured.
- `StackExchange.Redis` (2.13.1) is compatible with .NET 9.

## Result
No compatibility issues found during restore or build.
