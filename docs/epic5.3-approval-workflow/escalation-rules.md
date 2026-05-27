# Escalation Rules

## SLA-based Escalation
- If an L1 approval task sits in the queue for > 48 hours without action, it is automatically escalated to the L2 queue.
- Flagged visually in the UI with an "Escalated" badge.

## Amount-based Escalation
- Handled at transition time: If L1 approves a 1M THB loan (which has a 500k L1 limit), the workflow engine transitions the loan to `PendingApproval` (Level 2) instead of `Approved`.
