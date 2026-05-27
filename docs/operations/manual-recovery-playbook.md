# Manual Recovery Playbook

## 1. Stuck Reconciliation Handling
*   **Symptom**: Financial Transaction stuck in `Unknown` for > 4 hours.
*   **Action**: 
    1. Query Hisun via terminal using `TransactionId`.
    2. If successful, use `OverrideTransactionCommand` to mark as `Success` in DB2.
    3. If not found, mark as `Failed` and notify user to retry.

## 2. Replay Strategy
*   **Symptom**: Batch job failed midway due to DB2 deadlock.
*   **Action**: Identify the last processed `IdempotencyKey`. Restart job from that index.

## 3. Dead-Letter Recovery
*   **Symptom**: Notification service failed to send 1,000 SMS messages.
*   **Action**: Inspect `DeadLetterQueue` table. Fix the root cause (e.g., API key expired). Trigger `RetryFailedNotifications` job.

## 4. Duplicate Payment Investigation
*   **Symptom**: Customer reports being charged twice.
*   **Action**: Cross-reference `IdempotencyKey` and `CorrelationId` in `FinancialJournals`. Audit log will reveal if same key was reused for different amounts.

## 5. Manual Override Process
*   Overrides MUST be requested via ticket.
*   Execution requires two-person rule (Admin + Approver).
*   All manual overrides are logged in the `SystemOverrides` table.
