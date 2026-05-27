# Adapter Hardening Audit

## 1. MockHisunAdapter
*   **Current Assumptions**: Synchronous delay (100ms), deterministic failure on specific amounts (9999 for timeout, 8888 for reject).
*   **Production Contract**: Requires WCF client implementation. Must handle `FaultException` and mapping Hisun `RESP_CODE` to our `JournalStatus`.
*   **Hardening Needed**: Implement `VerifyTransactionStatusAsync` against a real Hisun endpoint. Add timeout configuration to `appsettings.json`.

## 2. MockAmloAdapter
*   **Current Assumptions**: Blocks if CitizenId starts with '999'.
*   **Production Contract**: REST API. Requires `HttpClient` with mutual TLS (mTLS).
*   **Hardening Needed**: Add Polly retry policy specifically for `HttpRequestException`.

## 3. MockApprovalEngine
*   **Current Assumptions**: Always succeeds or rejects based on a boolean. No database updates.
*   **Production Contract**: Must update `LOAN_MAST` and `WORKFLOW_HISTORY` in DB2.
*   **Hardening Needed**: Move logic into `ILCore.Application` or keep as a specialized service that orchestrates MediatR commands.

## 4. Generic Integration Hardening
*   **Correlation**: All outgoing HTTP/WCF calls MUST include the `X-Correlation-ID` header.
*   **Audit**: Request and Response payloads (masking PII) must be logged at the `Information` level during the migration phase.
