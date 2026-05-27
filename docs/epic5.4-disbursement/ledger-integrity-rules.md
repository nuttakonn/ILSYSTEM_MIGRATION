# Ledger Integrity Rules

## Immutable Ledger
- **Append-Only**: Financial journal entries (`FinancialJournals` table) are append-only. Once an entry is written, it cannot be `UPDATE`d or `DELETE`d.
- **Compensation**: To reverse a disbursement, an exact offsetting negative journal entry must be posted.

## Balancing Rules
- Debits must equal Credits for any complex multi-leg transaction (though loan disbursement is typically a single Debit to Loan Portfolio and Credit to Cash/Bank).
- The total `RequestedAmount` must exactly match the disbursement request.

## Business Date & Cutoff
- **Business Date**: Financial transactions use a logical `BusinessDate`, not just `DateTime.UtcNow`.
- **Cutoff**: Disbursements after 15:30 (or defined cutoff time) are recorded with the next day's `BusinessDate`.
- **Holidays**: Disbursement execution must validate against the `HolidayMaster` to prevent funding on bank holidays.
