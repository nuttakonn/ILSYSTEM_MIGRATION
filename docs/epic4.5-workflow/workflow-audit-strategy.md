# Workflow Audit Strategy

## Requirements
Every transition must be recorded with enough detail to reconstruct the entire lifecycle for compliance and troubleshooting.

## Audit Fields
- `ApplicationId`: Reference to the loan.
- `FromState`: Previous state.
- `ToState`: New state.
- `TriggeredBy`: User ID.
- `Timestamp`: UTC.
- `CorrelationId`: Link to the specific API request.
- `DecisionNotes`: Reasons for approval/rejection/rework.
- `Snapshot`: Optional JSON snapshot of critical data at the time of transition.

## Implementation
- Audit records are inserted as part of the same `IDb2TransactionScope` as the state change.
- Logs are enriched with `ApplicationId` and `CorrelationId` via Serilog.
- OpenTelemetry spans include the transition details for visual trace analysis.
