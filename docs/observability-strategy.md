# Observability Strategy

## Overview
Moving from a legacy WebForms system with arbitrary local log files to a distributed .NET 9 system requires structured, centralized observability.

## 1. Tracing (OpenTelemetry)
- **Tooling**: OpenTelemetry .NET SDK exported to an OTLP endpoint (Jaeger or Zipkin).
- **Implementation**: 
  - Every incoming HTTP request at the API Gateway receives an injected W3C `traceparent` header.
  - This Trace ID must flow through the Gateway -> Monolith -> DB2/MSSQL/External APIs.
- **Instrumentations Required**:
  - `AddAspNetCoreInstrumentation`
  - `AddHttpClientInstrumentation` (Crucial for Hisun/Amlo API visibility).
  - `AddSqlClientInstrumentation`

## 2. Logging (Serilog)
- **Format**: JSON structured logging in non-Development environments.
- **Enrichment**:
  - `MachineName`, `ThreadId`
  - `TraceId`, `SpanId` (From OpenTelemetry context).
  - `UserId`, `BranchId` (Extracted from JWT Claims middleware).
- **Log Levels**:
  - `Information`: Business workflow events (e.g., "Loan Submitted", "Amlo Checked").
  - `Warning`: Retries triggered by Polly, Validation failures.
  - `Error`: Unhandled exceptions, External API failures.

## 3. Metrics (OpenTelemetry)
- Core metrics to track:
  - `http.server.duration`: Response time for API endpoints.
  - `db.client.duration`: Performance of DB2 `iSeries` queries vs MSSQL queries.
  - `polly.circuitbreaker`: Count of open/half-open trips to external endpoints.

## 4. Error Tracking
- Unhandled errors must emit the `TraceId` back to the UI in the `ProblemDetails` response. This allows frontend users/support to provide a specific ID to DevOps to instantly find the exact log stack.