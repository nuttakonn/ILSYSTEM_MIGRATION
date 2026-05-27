# Repayment Flow Analysis

## Legacy Implementation Overview
- **Execution**: Cashiers process payments in WebForms (`Repayment.aspx`). Core Banking (Hisun) batch files also trigger daily automatic deductions.
- **Process**: Executes a DB2 stored procedure (`sp_ProcessRepayment`) which distributes the funds across Principal, Interest, Fees, and Penalties based on a hardcoded priority matrix.
- **Vulnerabilities**: Direct updates to the `LOAN_BALANCE` table without immutable transactional journals made historical reconstruction difficult.

## Modernization Strategy
- **Immutable Ledger**: Every repayment is recorded as a `RepaymentTransaction` linked to multiple `RepaymentAllocations` (e.g., 500 to Principal, 200 to Interest).
- **Engine Abstraction**: Implement `IRepaymentEngine` to deterministically calculate the allocation based on the loan's specific product rules, independent of the database persistence layer.
- **Idempotency**: All batch and manual payments must carry an `IdempotencyKey` to prevent double-posting during network retries.
