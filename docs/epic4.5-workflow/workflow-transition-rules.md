# Workflow Transition Rules

## Transition Guards
Transitions are only valid if all guards pass.

### Draft -> Submitted
- **Guard**: All mandatory fields (Citizen ID, Income, Collateral) present.
- **Guard**: AMLO check returns `Clear`.
- **Guard**: Duplicate detection returns `None`.

### Submitted -> PendingApproval
- **Guard**: NCB report received and parsed.
- **Guard**: Credit scoring completed.

### PendingApproval -> Approved
- **Guard**: Approver role matches required Level (L1/L2/L3).
- **Guard**: Approver `branch_id` matches loan `branch_id` (or user is Head Office).

## Error Handling
- **Invalid Transition**: Returns `400 Bad Request` with `ProblemDetails` explaining the violated guard.
- **Concurrent Update**: Uses version/ETag checking to prevent multiple users from acting on the same workflow state simultaneously.
