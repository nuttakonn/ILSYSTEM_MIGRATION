# Integration Failure Analysis

## External Systems
1. **AMLO Adapter**
   - **Timeout**: 5s.
   - **Retry**: 3 times with exponential backoff (Polly).
   - **Degraded State**: If completely down, block application submission (Fail Closed).

2. **NCB Adapter**
   - **Timeout**: 30s.
   - **Retry**: Not suitable for synchronous retries due to long latency. Use asynchronous polling or Webhooks.
   - **Degraded State**: Allow submission to `PendingNCB` state. Workflow engine pauses.

## Orchestration
- The `ValidationOrchestrator` coordinates these calls, capturing the specific HTTP status and exceptions into an `IntegrationSnapshot` for auditability.
