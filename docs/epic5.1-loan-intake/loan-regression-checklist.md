# Loan Regression Checklist

## Pre-Flight
- [ ] Workflow state machine foundation is integrated.
- [ ] Customer pilot migration is verified (Customer IDs are resolvable).

## Frontend Validation
- [ ] Multi-step form (Stepper) navigates correctly without losing state.
- [ ] Draft auto-saves to backend without disrupting UX.
- [ ] File uploads return success and store Document IDs in state.
- [ ] Validation errors (e.g., Amount out of bounds) block submission.

## Backend Validation
- [ ] `SubmitLoanCommand` enforces idempotency.
- [ ] Drafts are correctly deserialized and validated against domain rules.
- [ ] `LoanNumber` is generated according to standard patterns (e.g., `YYYY-Branch-Seq`).
- [ ] State transitions explicitly from `Draft` to `Submitted`.
- [ ] Audit log captures the `Submit` action with correlation ID.
- [ ] Rollback behaves correctly if customer linking fails.
