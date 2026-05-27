# Assignment Engine Design

## Responsibilities
- **Routing**: Assigns loans in `PendingApproval` to the correct branch/user queue based on Amount Level (L1/L2/L3).
- **Load Balancing**: Can round-robin assignments among eligible underwriters if configured.
- **Queue API**: Exposes `/api/v1/approvals/queue` filtered by the authenticated user's claims (`branch_id`, `role`).

## Abstraction
- `IAssignmentEngine` evaluates `IApprovalPolicyResolver` rules to determine eligible assignees.
