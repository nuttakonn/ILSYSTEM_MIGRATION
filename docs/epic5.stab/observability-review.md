# Observability Review

## Tracing & Correlation
- **Correlation ID**: The frontend generates a UUID `X-Correlation-ID` via Axios interceptors. The backend `CorrelationIdMiddleware` propagates this through the HttpContext.
- **OpenTelemetry**: Integrated seamlessly in `BuildingBlocks.Observability`. `AddAspNetCoreInstrumentation` and `AddHttpClientInstrumentation` ensure distributed tracing spans across YARP Gateway, ILCore, and Mock external adapters.

## Logging & Auditing
- **Structured Logging**: Serilog writes JSON-compatible, enriched logs (`ThreadId`, `ProcessId`, `Service`, `EnvironmentName`).
- **Audit Trails**: Decision snapshots (e.g., `DecisionSnapshot` in Validation) and immutable financial journals (`FinancialJournal`, `RepaymentTransaction`) provide append-only, business-level auditing required for compliance.

## Conclusion
Observability coverage is comprehensive, allowing for deep tracing of slow queries and integration timeouts.
