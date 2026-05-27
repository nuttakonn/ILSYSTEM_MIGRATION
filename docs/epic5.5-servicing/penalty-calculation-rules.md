# Penalty Calculation Rules

## Core Rules
- **Rate**: Standard penalty rate is +3% per annum above the base loan interest rate, up to a legal maximum of 15% combined.
- **Base**: Calculated strictly on the *overdue principal* amount, NOT the entire outstanding principal.
- **Accrual**: Accrues daily, calculated dynamically during the `GetLoanStatus` request and persisted only during a batch end-of-day process or when a repayment is applied.

## Waiving
- Branch Managers (L1) can waive up to 500 THB of penalties per month.
- Regional Managers (L2) can waive up to 5,000 THB.
- Waiving creates an explicit `WaiveJournal` entry; it does not simply delete the penalty from the database.
