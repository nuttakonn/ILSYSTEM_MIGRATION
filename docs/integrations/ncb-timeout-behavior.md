# NCB Timeout Behavior Analysis

## 1. Behavior Analysis
*   **Protocol**: XML / Batch.
*   **Latency**: Extremely variable. Can take from 30 seconds to several minutes depending on bureau load.
*   **Callback**: NCB provides an asynchronous callback (Webhook) or requires polling.

## 2. Timeout Semantics
*   **Sync Timeout**: API Gateway times out at 30s.
*   **Transition**: On sync timeout, move loan state to `PendingNCB`.

## 3. Idempotency Assumptions
*   NCB identifies requests by `CitizenID` + `RequestDate`.
*   Duplicate requests within the same day may return the cached result (and incur a fee).

## 4. Operational Fallback Behavior
*   If NCB is down for > 4 hours, operations may use a "Manual Credit Score" process using physical documents provided by the customer.
*   This triggers a "Manual Scoring" flag in the workflow audit.
