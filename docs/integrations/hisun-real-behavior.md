# Hisun Real Behavior Analysis

## 1. Request/Response Mapping
*   **Protocol**: WCF / SOAP over HTTPS.
*   **Request**: `TXN_REF` (Transaction Reference), `ACC_NO` (Account Number), `AMT` (Amount), `BRANCH_CODE`.
*   **Response**: `RESP_CODE`, `AUTH_CODE`, `TXN_ID` (Hisun internal ID).

## 2. Timeout Semantics
*   **Gateway Timeout**: Hisun Gateway usually times out at 30 seconds.
*   **Internal Processing**: Core banking can take up to 2 minutes for certain high-value disbursements.
*   **Unknown State**: If no response is received within 60 seconds, the transaction MUST be treated as `Unknown`.

## 3. Retry Safety
*   **Strict Rule**: **NO AUTOMATIC RETRIES** for the same `TXN_REF` without prior status verification.
*   **Status API**: Use `VerifyTransactionStatusAsync(TXN_REF)` to confirm if the transaction reached the core.

## 4. Duplicate Callback Handling
*   Hisun does not typically send callbacks; it relies on synchronous response or polling.
*   If callbacks are added, they must pass an `Idempotency-Key` which we map to our `FinancialJournal`.

## 5. Idempotency Assumptions
*   Hisun enforces idempotency on `TXN_REF` for 24 hours.
*   A second call with the same `TXN_REF` but different `AMT` will be rejected as a conflict.

## 6. Reconciliation Requirements
*   **Daily Sync**: Every night, a reconciliation batch must fetch all successful transactions from Hisun and match them against the `FinancialJournals` table in DB2.
*   **Mismatch Action**: Mark as `Reconciliation_Error` and notify the Finance Department.

## 7. Operational Fallback Behavior
*   If Hisun is offline, disbursement intent is stored in DB2 with `Pending` status.
*   Operations can "Force Success" manually if they confirm fund movement via the Hisun terminal directly.
