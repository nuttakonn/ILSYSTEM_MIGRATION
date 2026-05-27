# Logging Standards

## Structured Logging
- Format: JSON (Production) / Standard Console (Development).
- Tooling: Serilog.

## Mandatory Fields
- `TraceId`: From OpenTelemetry context.
- `CorrelationId`: From `X-Correlation-ID` header.
- `Service`: Name of the emitting service.
- `Environment`: Development, UAT, Production.

## Log Levels
- `Information`: High-level workflow milestones.
- `Warning`: Retries, business validation failures.
- `Error`: Unhandled exceptions, service degradation.
