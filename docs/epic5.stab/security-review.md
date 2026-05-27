# Security Review

## Authentication & Authorization
- **JWT Validation**: Globally enforced via `AddCustomJwtAuthentication` in `BuildingBlocks`.
- **Policy Enforcement**: Endpoints correctly require specific policies (e.g., `action:loan:originate`, `action:loan:approve`) rather than hardcoded roles.
- **Permission Caching**: `RedisPermissionContext` effectively abstracts the mapping of legacy roles to modern claims without bloat in the JWT.

## Vulnerability Mitigation
- **Replay Attacks**: Mitigated for critical endpoints via `IdempotencyKey`.
- **Over-trusting Frontend**: The backend strictly recalculates and validates logic (e.g., Penalty calculation, DSR validation) rather than trusting client payloads.
- **Sensitive Logging**: Serilog configurations and OpenTelemetry instrumentation are set up without explicitly logging sensitive PII payloads (further masking policies should be validated in production).

## Conclusion
The security posture is strong, aligning with enterprise Zero-Trust principles.
