# ADR 006: Reconciliation Architecture

## Status
Accepted

## Context
Integrations with external banking systems (Hisun) can time out, leaving the loan application in an "Unknown" state (request sent, but response lost).

## Decision
We will implement a **Reconciliation Architecture**. High-risk transactions enter a `Pending/Unknown` state on timeout. Background workers then poll external status APIs to resolve these into `Success` or `Failed`.

## Alternatives Considered
*   **Synchronous Wait**: Leads to connection exhaustion and poor UX on long-latency calls.
*   **Auto-Rollback on Timeout**: Dangerous, as the external system might have actually processed the request.

## Consequences
*   **Positive**: Accurate ledger state, automated recovery from network failures, decoupled integration logic.
*   **Negative**: Complexity of state management (`Unknown` state), requires background job infrastructure.

## Tradeoffs
Trading immediate finality for guaranteed eventual consistency and system resilience.

## Migration Impact
The UI must be built to handle "Processing" or "Pending Reconciliation" states gracefully.

## Operational Impact
Requires monitoring of reconciliation jobs to ensure "stuck" transactions are resolved within SLAs.

## Rollback Considerations
Critical for financial safety; cannot be rolled back without risking data corruption.
