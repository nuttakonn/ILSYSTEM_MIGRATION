# Approval Matrix & Hierarchy

## Overview
Approvals are routed based on a combination of Branch, Loan Amount, and User Role. This preserves the legacy hierarchical control while allowing for dynamic re-routing.

## Hierarchy Levels
| Level | Role | Max Amount (THB) | Notes |
| :--- | :--- | :--- | :--- |
| `L1` | Branch Manager | 500,000 | Can approve within their assigned branch. |
| `L2` | Regional Manager | 2,000,000 | Can approve within their region. |
| `L3` | Head Office / Committee | Unlimited | Required for high-risk or large loans. |

## Routing Rules
- **Branch Restriction**: Users can only see and approve loans within their authorized `branch_id`.
- **Escalation**: If an L1 manager rejects, the state moves to `Rejected`. If they approve but the amount > 500k, state moves to `PendingApproval (L2)`.
- **Delegation**: Users can delegate their approval authority to a peer or superior for a specific date range (managed in Identity Service).
