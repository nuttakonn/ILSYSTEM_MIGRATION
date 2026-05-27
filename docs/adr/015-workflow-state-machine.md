# ADR 015: Workflow State Machine Strategy

## Status
Accepted

## Context
Legacy workflow state was managed via implicit flags and `Session` variables, leading to unpredictable transitions and hard-to-trace bugs.

## Decision
We will implement an **Explicit Workflow State Machine**. Transitions are governed by a central set of states (`Draft`, `Submitted`, etc.) and protected by explicit `Guard` logic.

## Alternatives Considered
*   **Event-Driven (Status-only)**: Hard to enforce valid transition paths (e.g., preventing skip-approval).

## Consequences
*   **Positive**: Deterministic behavior, audit-safe transitions, clear business logic, easy to visualize workflow progress.
*   **Negative**: More rigid than the legacy system (which may be a shock to some users initially).

## Tradeoffs
Trading some "flexibility" for absolute business process integrity and auditability.

## Migration Impact
Legacy status codes must be carefully mapped to the new `WorkflowState` enum.

## Operational Impact
Enables the "Workflow History" view for users and auditors.

## Rollback Considerations
Crucial for compliance; once implemented, it becomes the source of truth for all loan lifecycles.
