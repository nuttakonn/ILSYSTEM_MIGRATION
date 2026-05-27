# Reconciliation Strategy

## Overview
Because network requests to external banking systems (Hisun) can fail or time out (leaving the system in an "Unknown" state), we require a robust reconciliation strategy.

## State Management
- `Pending`: Intention to disburse written to local DB2.
- `Unknown/Timeout`: Hisun API timed out. We do not know if funds moved.
- `Success`: Funds moved.
- `Failed`: Hisun explicitly rejected the transaction (e.g., invalid account).

## Reconciliation Job
1. A timed background worker (or manual trigger) polls all journals in the `Unknown` state.
2. The worker calls a specific `IHisunService.VerifyTransactionStatusAsync(transactionId)` endpoint.
3. If Hisun reports `Success`, the job updates the local DB2 state to `Success` and completes the workflow transition.
4. If Hisun reports `NotFound`/`Failed`, the job updates local state to `Failed` and allows the user to retry (generating a NEW idempotency key).

## Replay Safety
- The reconciliation process itself must be idempotent and safe to run concurrently.
