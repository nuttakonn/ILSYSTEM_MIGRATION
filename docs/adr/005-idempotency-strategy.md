# ADR 005: Idempotency Strategy

## Status
Accepted

## Context
Distributed systems are prone to network timeouts and retries. In financial operations, a retry must not result in double-booking (e.g., double-disbursement).

## Decision
We will enforce an **Idempotency Strategy** for all state-changing financial operations. Clients must provide a unique `IdempotencyKey` (UUID). The backend validates this key against processed transactions.

## Alternatives Considered
*   **Optimistic UI only**: Does not protect against actual API retries.
*   **Database Unique Constraints**: Useful but doesn't allow returning the *cached result* of the previous successful call gracefully.

## Consequences
*   **Positive**: Safe retries, protection against double-booking, improved reliability.
*   **Negative**: Requires persistent storage for keys (DB or Redis), adds a lookup step to handlers.

## Tradeoffs
Trading a small amount of performance (the lookup) for critical financial safety.

## Migration Impact
Requires the frontend to generate and persist keys during multi-step wizards or retry loops.

## Operational Impact
Significantly reduces support tickets related to "duplicate transactions" during network instability.

## Rollback Considerations
None. Idempotency is a fundamental requirement for financial microservices.
