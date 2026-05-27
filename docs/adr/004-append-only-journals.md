# ADR 004: Append-only Financial Journals

## Status
Accepted

## Context
Legacy financial state updates were often done via direct column updates in `LOAN_BALANCE` tables, making it difficult to audit historical state or reconcile with core banking.

## Decision
We will adopt an **Append-only Financial Journal** strategy. Every financial change (disbursement, repayment, interest accrual) must result in an immutable record in a journal table.

## Alternatives Considered
*   **Direct Balance Update**: Simple but lacks auditability and makes reconciliation high-risk.

## Consequences
*   **Positive**: Perfect audit trail, easier reconciliation, ability to "replay" transactions to reconstruct balance state, high financial integrity.
*   **Negative**: Requires more storage, complex "reversal" logic (no hard deletes/updates).

## Tradeoffs
Trading storage and slightly more complex read logic for absolute financial correctness and auditability.

## Migration Impact
Significant. Requires mapping legacy direct-update logic into a multi-step journal + balance update flow.

## Operational Impact
Simplifies end-of-day (EOD) and month-end processing by providing a clear transaction log.

## Rollback Considerations
Correction requires posting an offsetting entry; once committed, a journal entry is never modified.
