# Workflow State Machine Design

## Overview
The platform moves away from implicit, event-driven status flags in WebForms and ViewState to an explicit, central State Machine. This ensures that every loan application follows a deterministic path.

## Loan Origination States
| State | Description |
| :--- | :--- |
| `Draft` | Initial entry, missing mandatory data or documents. |
| `Submitted` | Data complete, passed initial automated validations (AMLO, Blacklist). |
| `PendingNCB` | Waiting for National Credit Bureau response. |
| `UnderReview` | Assigned to a Loan Officer for verification. |
| `PendingApproval` | Awaiting Level 1/2/3 approval based on hierarchy. |
| `Approved` | Final approval granted. |
| `Rejected` | Application denied (Final state). |
| `Rework` | Sent back from approval to UnderReview for corrections. |
| `Disbursed` | Loan funds released. |
| `Cancelled` | Withdrawn by customer or staff before completion. |

## State Machine Principles
1. **Explicit Transitions**: Transitions only occur through validated commands (e.g., `SubmitApplicationCommand`).
2. **Guards**: Each transition is protected by business rules (e.g., `Approved` requires `PendingApproval`).
3. **Immutability**: Once a state is reached, the transition history is immutable.
