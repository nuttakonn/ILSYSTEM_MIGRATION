# INTEGRATION REALITY MATRIX

This matrix tracks the real-world operational status and failure behavior of all external dependencies.

| System | Protocol | Primary Owner | Failure Impact | Modern Behavior (ACL) | Status |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **Hisun (Core)** | WCF / SOAP | Core Banking Team | **Critical**: Cannot disburse or sync CIF. | Enter `Unknown` state; trigger Reconciliation Job. | Mock (Validated) |
| **AMLO** | REST / JSON | AMLO Department | **High**: Cannot onboard new customers. | Fail Closed; block `CreateCustomerCommand`. | Mock (Validated) |
| **NCB** | XML / Batch | Credit Bureau | **Medium**: Delayed origination. | Move to `PendingNCB` state; async notification. | Mock (Validated) |
| **SMS Gateway** | HTTP | Telco Provider | **Low**: OTP/Notif delay. | Fire & Forget; queue for retry. | Mock (Validated) |
| **Redis** | RESP | Internal DevOps | **Medium**: Auth/Cache failure. | Fail Open (Direct DB) for Master Data; Fail Closed for Auth. | Healthy |
| **SQL Server** | TDS | DB Admin | **Critical**: Auth/Config loss. | System Downtime; standard failover cluster. | Healthy |
| **DB2** | DRDA | Mainframe Team | **Critical**: Financial loss. | System Downtime; `IDb2TransactionScope` ensures integrity. | Healthy |

## Failure Handling Strategy
1. **The "Unknown" State**: For high-risk financial calls (Hisun), any response other than `200 OK` or a clear `Business Error` results in an `Unknown` state.
2. **Idempotency Propagation**: Our `CorrelationId` and `TransactionReference` are mapped to the upstream system's unique identifier to ensure 1:1 mapping during reconciliation.
3. **Manual Overrides**: All automated integrations must provide a "Manual Override" path for operations in case of sustained third-party downtime.
