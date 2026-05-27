# Collections Workflow

## Strategy
- Loans entering the `Past Due` bucket trigger an automatic assignment to the local Branch queue.
- Loans entering the `NPL` bucket trigger an escalation to the centralized Head Office Collections Department.

## Activities
- **Promise to Pay (PTP)**: Collection agents record a PTP date. If the date passes without a matching `RepaymentTransaction`, the SLA is breached, and the loan escalates.
- **Field Visit**: Tracked as an activity. Incurs a Collection Fee applied to the loan balance.

## Immutability
- Collection notes and activities cannot be deleted once saved. They form part of the legal audit trail required for court proceedings.
