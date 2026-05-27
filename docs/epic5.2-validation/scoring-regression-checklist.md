# Scoring Regression Checklist

## Validation
- [ ] Ensure `IEligibilityRule` engine executes asynchronously and returns explainable results.
- [ ] Test AMLO integration timeout behavior (Polly retries triggered).
- [ ] Test Debt Service Ratio (DSR) calculation matches DB2 SP output.

## Backend
- [ ] `DecisionSnapshot` is successfully serialized and stored in DB2 within `IDb2TransactionScope`.
- [ ] External API timings are recorded via OpenTelemetry spans.
- [ ] Policy authorization (`action:loan:evaluate`) applied correctly.

## Frontend
- [ ] Eligibility warnings/errors displayed clearly in the UI, mapping to specific rule failures.
- [ ] Scoring visualization updates optimistically.
- [ ] UI provides "Retry NCB" functionality for degraded states.
