# ADR 013: OpenTelemetry Observability

## Status
Accepted

## Context
Troubleshooting issues in a distributed microservices architecture without centralized tracing is nearly impossible.

## Decision
We will implement **OpenTelemetry** as the standard for distributed tracing and metrics across all services.

## Alternatives Considered
*   **Custom Logging only**: Lacks the visual "span" relationship needed to trace a request through the Gateway to multiple services.
*   **Proprietary APMs**: High cost and vendor lock-in.

## Consequences
*   **Positive**: Vendor-neutral observability, deep visibility into slow transactions, automatic integration with .NET 10.
*   **Negative**: Overhead of telemetry collection, requires a collector (e.g., Jaeger/Otel Collector).

## Tradeoffs
Trading minor performance overhead for critical diagnostic capabilities.

## Migration Impact
Enables the "Correlation aware" audit trail required by business rules.

## Operational Impact
Requires infrastructure for ingestion and visualization (Grafana/Loki/Tempo or similar).

## Rollback Considerations
None. Observability is a mandatory foundation for production-ready microservices.
