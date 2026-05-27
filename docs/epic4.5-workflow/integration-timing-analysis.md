# Integration Timing Analysis

## Critical Path Timings
External dependencies significantly impact workflow transition latency.

| Integration | Typical Latency | Workflow Impact | Strategy |
| :--- | :--- | :--- | :--- |
| **AMLO** | < 2s | Blocking (Synchronous) | Fail fast, block creation. |
| **NCB** | 30s - 2m | Async (Polling) | Move state to `PendingNCB`. |
| **Hisun** | 1s - 5s | Sync/Async | Retry if sync fails. |
| **SMS** | < 1s | Fire & Forget | Do not block transition. |

## Strategy
- **Synchronous**: Only for low-latency, mandatory checks (AMLO).
- **Asynchronous**: For high-latency or non-critical path integrations. Use TanStack Query polling or WebSockets to update the frontend when a state changes from `PendingNCB` to `UnderReview`.
