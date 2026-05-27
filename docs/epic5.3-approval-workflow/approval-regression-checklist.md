# Approval Regression Checklist

## Pre-Flight
- [ ] Workflow state machine foundation is robust and accessible.

## Backend
- [ ] Optimistic concurrency prevents double-approval.
- [ ] Transition logs capture `ApproverId`, `Decision`, `Notes`, and `Timestamp`.
- [ ] Escalation logic correctly routes to L2 when L1 limits are exceeded.

## Frontend
- [ ] Approval Queue real-time refresh (TanStack Query).
- [ ] Decision Dialog captures mandatory notes for Reject/Rework.
- [ ] Workload and SLA indicators (e.g., Red/Yellow/Green SLAs) render correctly.
