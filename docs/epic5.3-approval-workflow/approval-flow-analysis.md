# Approval Flow Analysis

## Legacy Implementation
- **UI**: WebForms queue (`ApprovalQueue.aspx`).
- **State**: Approval buttons updated DB2 columns directly via stored procedures. Hidden flags determined routing.
- **Concurrency**: Often lacked strict optimistic concurrency, leading to "stale action" overwrites if two managers opened the same loan.

## Modernization Strategy
- **Engine Abstraction**: `IApprovalEngine` handles the transition logic explicitly.
- **Concurrency**: Implement Optimistic Concurrency Control (OCC) using an `ETag` or `RowVersion` attached to the approval task.
- **Audit Logging**: Every decision (Approve/Reject/Rework) generates an immutable `DecisionLog` record.
