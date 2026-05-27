# Audit Strategy

## Foundation
Auditing is a critical requirement for financial and enterprise systems. The migration preserves and enhances the legacy audit behavior by leveraging structured logging and correlation tracking.

## Audit Events
1. **Login/Logout**: Captured by the Identity Service. Includes IP address, user agent, and success/failure status.
2. **Permission Evaluation**: Denied authorization attempts are logged as security events.
3. **Data Modification**: Changes to critical domain entities emit audit events containing `TraceId`, `CorrelationId`, and `UserId`.

## Implementation
- **Correlation**: The `X-Correlation-ID` header groups related actions across services.
- **Traceability**: OpenTelemetry ensures that an audit log entry in one service can be traced back to the Gateway and frontend action.
- **Enrichment**: Serilog automatically enriches log entries with the user context from the active JWT.

## Security
- Audit logs must never contain PII or sensitive secrets (e.g., passwords, full SSNs).
- Audit data should be shipped to a secure, immutable log aggregator.
