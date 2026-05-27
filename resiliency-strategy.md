# Resiliency Strategy

## Transient Fault Handling
- **Retries**: 3 retries with exponential backoff (2, 4, 8 seconds) for transient HTTP errors (5xx, 408).
- **Circuit Breaker**: Trips after 5 consecutive failures for 30 seconds to prevent cascading failures.

## Implementation
- Policies are centralized in `BuildingBlocks.Resilience`.
- Services use `AddDefaultResiliencePolicies()` when registering HttpClients.

## Timeout Strategy
- Default request timeout is set to 30 seconds.
- Critical legacy integrations (DB2/Hisun) may require custom timeout configurations.
