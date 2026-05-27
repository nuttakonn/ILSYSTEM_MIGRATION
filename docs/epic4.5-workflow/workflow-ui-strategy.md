# Workflow UI Strategy

## User Experience
The frontend must guide the user through the complex state machine without exposing internal complexity.

## Stepper Component
- Visual representation of the `Draft -> Submitted -> ... -> Disbursed` flow.
- Highlights the current state and disables non-reachable actions.

## Approval Queue
- Unified dashboard for managers.
- Grouping by `branch_id` and `AmountLevel` (L1/L2/L3).
- Badges indicating "Overdue" or "High Priority".

## Optimistic Updates
- Use TanStack Query optimistic updates for UI responsiveness.
- If the backend transition fails (e.g., guard violation), automatically roll back the UI state and display a clear `ProblemDetails` error.
