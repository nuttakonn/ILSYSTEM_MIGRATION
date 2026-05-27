# Servicing Regression Checklist

## Financial Verification
- [ ] Processing a repayment correctly allocates funds according to the priority matrix.
- [ ] Penalty calculation matches legacy outputs for a given overdue principal and days.
- [ ] Waiving a penalty generates a compensating journal entry, not a hard delete.
- [ ] End-of-day balance calculations correctly reflect all daytime allocations.

## Workflow Consistency
- [ ] Loans crossing the 90-day overdue threshold automatically transition to NPL status.
- [ ] PTP dates are correctly tracked and trigger SLA alerts if missed.

## Frontend & Backend Integration
- [ ] `IRepaymentEngine` handles idempotent requests correctly.
- [ ] Repayment History UI displays an immutable, chronological list of transactions.
- [ ] Collections Dashboard correctly surfaces escalated loans to the appropriate manager.
