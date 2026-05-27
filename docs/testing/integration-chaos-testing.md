# Integration Chaos Testing Plan

## 1. DB2 Timeout Simulation
*   **Scenario**: DB2 transaction exceeds 30s during `SubmitLoanApplication`.
*   **Target**: ILCore API.
*   **Expected Behavior**: API returns 504. `IDb2TransactionScope` auto-rolls back. No partial records in `LOAN_MAST`.

## 2. Hisun Timeout Simulation
*   **Scenario**: `IHisunService.DisburseFundsAsync` hangs for 60s.
*   **Target**: `DisburseLoanCommand`.
*   **Expected Behavior**: `FinancialJournal` enters `Unknown` state. Loan status stays `PendingDisbursement`. Reconciliation job triggered.

## 3. AMLO Partial Failure
*   **Scenario**: AMLO returns 500 but still returns a `reference_no`.
*   **Target**: `MockAmloAdapter`.
*   **Expected Behavior**: Retry logic kicks in. If persistent failure, block submission.

## 4. Duplicate Callback
*   **Scenario**: Core banking sends same status response twice within 100ms.
*   **Expected Behavior**: Idempotency check in `FinancialJournal` prevents duplicate ledger posting.

## 5. Retry Storm
*   **Scenario**: Frontend enters infinite loop retrying a failed 401 response.
*   **Expected Behavior**: Gateway rate-limiting kicks in. Account locked in Redis for 5 minutes.

## 6. Redis Unavailable
*   **Scenario**: Redis container stopped.
*   **Expected Behavior**: Permission check fails. Identity Service should fail closed (Security first).

## 7. YARP Downstream Failure
*   **Scenario**: `ILCore` service down.
*   **Expected Behavior**: Gateway returns 503 with custom Error Contract (`ProblemDetails`).
