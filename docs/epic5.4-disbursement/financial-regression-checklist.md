# Financial Regression Checklist

## Ledger Verification
- [ ] Disbursement creates an immutable record in `FinancialJournals`.
- [ ] Duplicate execution with the same Idempotency Key returns the cached successful result without calling Hisun again.
- [ ] Cutoff rules correctly apply the next `BusinessDate`.

## Integration Validation
- [ ] Timeout scenarios result in an `Unknown` status (not a hard rollback of the intent).
- [ ] Reconciliation job correctly resolves `Unknown` states by querying the mock Hisun adapter.

## Workflow Consistency
- [ ] The `LoanApplication` state transitions to `Disbursed` only after confirmed success.
- [ ] Audit logs capture the exact `TransactionReference` and user initiating the disbursement.

## Frontend
- [ ] The UI clearly indicates `Disbursed`, `Pending`, or `Failed`.
- [ ] The "Disburse" button disables and shows a spinner immediately on click to prevent double-clicks (optimistic UI protection).
- [ ] Transactions timeline displays the immutable journal history.
