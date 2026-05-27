# Loan Transaction Analysis

## DB2 Legacy Behavior
- Submission executes a massive stored procedure `sp_SubmitLoanApplication`.
- The procedure generates the `LoanNumber`, inserts into `LOAN_MAST`, `LOAN_CUST`, `LOAN_COLLATERAL`, and updates workflow status.

## Modern Abstraction
- **Sequence Generation**: The `LoanNumber` must be generated safely. We will use a dedicated `ISequenceGenerator` that requests a block of numbers or relies on a specific DB2 sequence object.
- **Transaction Scope**: The entire submission process (inserting master, linking customers, linking documents, writing audit) is wrapped in `IDb2TransactionScope`.
- **Rollback**: Any violation (e.g., duplicate loan number constraint, missing customer record) rolls back the entire transaction. Draft data remains untouched to allow the user to correct and retry.
